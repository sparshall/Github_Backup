using EA.Email;
using EA.FileIO;
using Microsoft.Extensions.Options;
using atrpaydedctowdpay.Options;
using atrpaydedctowdpay.Data;

using Microsoft.Extensions.Logging;
using atrpaydedctowdpay.Models;
using System;
using System.Collections.Generic;
using atrpaydedctowdpay.Configuration;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using EA.Email.Validation;

namespace atrpaydedctowdpay.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly ProcessDataConfiguration _processDataConfiguration;
        private readonly ICustomEmailObjects<CustomEmailWarningMessagesModel> _emailService;

        private readonly IntDBContext _intDbContext;
        private readonly SisDBContext _sisDbContext;

        private readonly IFileInput<InputPayrollFileModel> _inputPayrollFile;
        private readonly IFileOutput<OutputPayrollFileModel> _outputPayrollFile;

        public ProcessData(
                ILogger<ProcessData> logger,
                IOptions<DRATaskOptions> dRATaskOptions,
                IOptions<DRAFileIOOptions> draFileIOOptions,
                IOptions<ProcessDataConfiguration> processDataConfiguration,
                ICustomEmailObjects<CustomEmailWarningMessagesModel> emailService,
                IntDBContext intDbContext,
                SisDBContext sisDbContext,
                IFileInput<InputPayrollFileModel> inputPayrollFile,
                IFileOutput<OutputPayrollFileModel> outputPayrollFile
            )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value;
            _processDataConfiguration = processDataConfiguration.Value;
            _emailService = emailService;
            _intDbContext = intDbContext;
            _sisDbContext = sisDbContext;
            _inputPayrollFile = inputPayrollFile;
            _outputPayrollFile = outputPayrollFile;

        }

        /// <summary>
        /// extract payroll file into working set
        /// </summary>
        public int Extract(string draId, string correlationID, DateTime startupDateTime)
        {
            // truncate working set
            _intDbContext.TruncateWorkingSet();

            // read records from input file
            var inputFileRecordsEnumerator = _inputPayrollFile.DeserializeTextFileToCollection(_dRAFileIOOptions.InputPath, _dRAFileIOOptions.InputFile, ",").GetEnumerator();

            var totalCount = 0;         // total count loaded
            var continuePaging = true;  // loop control
            while (continuePaging)      // true if last page query returned a full page of data
            {
                // disposal will release tracking
                using var intContextForPaging = _intDbContext.NewContext();

                var pageCount = 0;
                foreach (var inputFileRecord in fetchNextPageFromInputFile(inputFileRecordsEnumerator, _processDataConfiguration.IntWorkingSetPageSize))
                {
                    var workingSet = new WorkingSet(inputFileRecord);
                    intContextForPaging.WorkingSet.Add(workingSet);
                    pageCount++;
                }
                intContextForPaging.SaveChanges();
                totalCount += pageCount;
                continuePaging = pageCount >= _processDataConfiguration.IntWorkingSetPageSize;
            }

            return totalCount;

            // page the delta population that is ready to process (that passed validation)
            List<InputPayrollFileModel> fetchNextPageFromInputFile(IEnumerator<InputPayrollFileModel> inputFileRecords, int pageSize)
            {
                var results = new List<InputPayrollFileModel>();
                while (inputFileRecords.MoveNext())
                {
                    results.Add(inputFileRecords.Current);
                    if (results.Count == pageSize) break;
                }
                return results;
            }
        }


        /// <summary>
        /// transform working set
        /// </summary>
        public int TransformData(string draId, string correlationID, DateTime startupDateTime)
        {

            var totalCount = 0;         // total count loaded
            var lastWupid = -1;         // for paging by key
            var continuePaging = true;  // loop control
            while (continuePaging)      // true if last page query returned a full page of data
            {
                // disposal will release tracking
                using var intContextForPaging = _intDbContext.NewContext();

                var pageCount = 0;
                foreach (var workingSet in queryReadyWorkingSetPage(intContextForPaging, lastWupid, _processDataConfiguration.IntWorkingSetPageSize))
                {
                    try
                    {
                        // validate the entity
                        var safeToContinue = workingSet.IsValid(ValidationSeverity.Information);
                        if (!safeToContinue)
                        {
                            workingSet.ValidationStatus = WorkingSet.Statuses.Invalid.ToString();
                            workingSet.ValidationMessage = "$People validation error : {workingSet.ObjectIdentifier}; Messages: " + string.Join(",", workingSet.Errors.Select(t => t.Message));
                        }

                        // get the employee id
                        if (safeToContinue)
                        {
                            workingSet.EmployeeId = getEmployeeId(workingSet.WuPeopleId);
                            if (string.IsNullOrEmpty(workingSet.EmployeeId))
                            {
                                workingSet.ValidationMessage = $"Unable to locate the people table entry for WuPeopleId '{workingSet.WuPeopleId}' ";
                                workingSet.ValidationStatus = WorkingSet.Statuses.Failed.ToString();
                                safeToContinue = false;
                            }
                        }

                        // transformed
                        if (safeToContinue)
                            workingSet.ValidationStatus = WorkingSet.Statuses.Transformed.ToString();
                    }
                    catch (Exception e)
                    {
                        workingSet.ValidationMessage = $"Transform() failed with exception: {e.ToString()}";
                        workingSet.ValidationStatus = WorkingSet.Statuses.Failed.ToString();
                        _logger.LogError(e, $"{draId}, {correlationID}, ProcessData.Transform() failed");
                    }

                    lastWupid = workingSet.WuPeopleId;
                    pageCount++;
                }
                intContextForPaging.SaveChanges();
                totalCount += pageCount;
                continuePaging = pageCount >= _processDataConfiguration.IntWorkingSetPageSize;
            }

            return totalCount;

            // page the delta population that is ready to process (that passed validation)
            IQueryable<WorkingSet> queryReadyWorkingSetPage(IntDBContext _context, int lastWupid, int pageSize)
            {
                return _context.WorkingSet
                        .Where(w =>
                               w.ValidationStatus == "Extracted"
                            && w.WuPeopleId > lastWupid)
                        .OrderBy(w => w.WuPeopleId)
                        .Take(pageSize);
            }

            // get the employee id using the wupeopleid
            string getEmployeeId(int wuPeopleId)
            {
                var result = _sisDbContext.AtriumPeopleDelta.AsNoTracking().Where(d => d.atmp_wupid == wuPeopleId).SingleOrDefault();
                return result?.atmp_emplid;
            }

        }

        /// <summary>
        /// load working set into output file
        /// </summary>
        public int WriteData(string draId, string correlationID, DateTime startupDateTime)
        {
            // results to write
            var outputPayrollResults = new List<OutputPayrollFileModel>();

            var totalCount = 0;         // total count loaded
            var lastWupid = -1;         // for paging by key
            var continuePaging = true;  // loop control
            while (continuePaging)      // true if last page query returned a full page of data
            {
                // disposal will release tracking
                using var intContextForPaging = _intDbContext.NewContext();

                var pageCount = 0;
                foreach (var workingSet in queryTransformedWorkingSetPage(intContextForPaging, lastWupid, _processDataConfiguration.IntWorkingSetPageSize))
                {
                    try
                    {
                        var outputPayrollResult = new OutputPayrollFileModel()
                        {
                            Source = workingSet.Source,
                            EmployeeId = workingSet.EmployeeId,
                            Pay_Group = workingSet.Pay_Group,
                            Deduction_Code = workingSet.Deduction_Code,
                            Ongoing = workingSet.Ongoing,
                            Start_Date = workingSet.Start_Date,
                            End_Date = workingSet.End_Date,
                            Frequency = workingSet.Frequency,
                            Total = workingSet.Total
                        };
                        outputPayrollResults.Add(outputPayrollResult);
                        workingSet.ValidationStatus = WorkingSet.Statuses.Loaded.ToString();
                    }
                    catch (Exception e)
                    {
                        workingSet.ValidationMessage = $"Transform() failed with exception: {e.ToString()}";
                        workingSet.ValidationStatus = WorkingSet.Statuses.Failed.ToString();
                        _logger.LogError(e, $"{draId}, {correlationID}, ProcessData.Write() failed");
                    }

                    lastWupid = workingSet.WuPeopleId;
                    pageCount++;
                }
                intContextForPaging.SaveChanges();
                totalCount += pageCount;
                continuePaging = pageCount >= _processDataConfiguration.IntWorkingSetPageSize;
            }

            // save file
            payrollFilesave();

            // return count
            return outputPayrollResults.Count;

            // page the delta population that is ready to process (that passed validation)
            IQueryable<WorkingSet> queryTransformedWorkingSetPage(IntDBContext _context, int lastWupid, int pageSize)
            {
                return _context.WorkingSet
                        .Where(w =>
                               w.ValidationStatus == "Transformed"
                            && w.WuPeopleId > lastWupid)
                        .OrderBy(w => w.WuPeopleId)
                        .Take(pageSize);
            }

            /// <summary>
            /// save results to a file
            /// </summary>
            void payrollFilesave()
            {
                SerializeToTextFileOptions fileOptions = new()
                {
                    Separator = "|",
                    IncludeHeader = false,
                    AppendToExistingFile = false,
                    OverwriteExistingFile = true
                };

                string outPutPath = _dRAFileIOOptions.OutputPath;
                string filename = _dRAFileIOOptions.OutputFile;

                _outputPayrollFile.SerializeCollectionToTextFile(outputPayrollResults, outPutPath, filename, fileOptions);

            }
        }

        public bool SendWarningEmail(string draId, string correlationID, DateTime startupDateTime)
        {
            // results to write
            var emailMessages = new List<CustomEmailWarningMessagesModel>();

            var totalCount = 0;         // total count loaded
            var lastWupid = -1;         // for paging by key
            var continuePaging = true;  // loop control
            while (continuePaging)      // true if last page query returned a full page of data
            {
                // disposal will release tracking
                using var intContextForPaging = _intDbContext.NewContext();

                var pageCount = 0;
                foreach (var workingSet in queryUnloadedWorkingSetPage(intContextForPaging, lastWupid, _processDataConfiguration.IntWorkingSetPageSize))
                {
                    try
                    {
                        var emailResult = new CustomEmailWarningMessagesModel()
                        {
                            ID = workingSet.ObjectIdentifier,
                            Level = workingSet.ValidationStatus,
                            Message = workingSet.ValidationMessage,
                            WhatToDo = "Correct input file or data in Atrium"
                        };
                        emailMessages.Add(emailResult);
                    }
                    catch (Exception e)
                    {
                        workingSet.ValidationMessage = $"Transform() failed with exception: {e.ToString()}";
                        workingSet.ValidationStatus = WorkingSet.Statuses.Failed.ToString();
                        _logger.LogError(e, $"{draId}, {correlationID}, ProcessData.Write() failed");
                    }

                    lastWupid = workingSet.WuPeopleId;
                    pageCount++;
                }
                intContextForPaging.SaveChanges();
                totalCount += pageCount;
                continuePaging = pageCount >= _processDataConfiguration.IntWorkingSetPageSize;
            }

            // don't send email if it's going to be empty!
            if (!emailMessages.Any()) return false;

            // send it!
            _emailService.SendCustomList(emailMessages);
            return true;

            // page the delta population that is ready to process (that passed validation)
            IQueryable<WorkingSet> queryUnloadedWorkingSetPage(IntDBContext _context, int lastWupid, int pageSize)
            {
                return _context.WorkingSet
                        .Where(w =>
                               w.ValidationStatus != "Loaded"
                            && w.WuPeopleId > lastWupid)
                        .OrderBy(w => w.WuPeopleId)
                        .Take(pageSize);
            }


        }
    }
}