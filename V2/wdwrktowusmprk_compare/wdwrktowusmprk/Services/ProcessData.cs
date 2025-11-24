using wdwrktowusmprk.Models;
using wdwrktowusmprk.Options;
using EA.Email;
using EA.FileIO;
using Microsoft.Extensions.Options;
using EA.Mulesoft;
using wdwrktowusmprk.Data;
using EA.Email.Validation;
using Microsoft.EntityFrameworkCore;
using EA.TaskRunner.Exceptions;

namespace wdwrktowusmprk.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly IEmailService _emailService;
        private readonly IntDbContext _intDBContext;
        private readonly IIntegrationDatabaseWrapper _integrationDatabaseWrapper;
        private readonly IMulesoftManager _mulesoftManager;
        private int workerCount = 0;
        private readonly IFileOutput<WorkerToWUSMParking> _fileOutput;
        List<ValidationError> validationError;
        List<WorkerToWUSMParking> validworkerToWUSMParkings;

        public ProcessData(ILogger<ProcessData> logger,
                IOptions<DRATaskOptions> dRATaskOptions,
                IOptions<DRAFileIOOptions> draFileIOOptions,
                IEmailService emailService,
                IntDbContext intDBContext,
                IIntegrationDatabaseWrapper integrationDatabaseWrapper,
                IMulesoftManager mulesoftManager,
                IFileOutput<WorkerToWUSMParking> fileOutput
            )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value;
            _emailService = emailService;
            _intDBContext = intDBContext;
            _integrationDatabaseWrapper = integrationDatabaseWrapper;
            _mulesoftManager = mulesoftManager;
            _fileOutput = fileOutput;
            validworkerToWUSMParkings = new List<WorkerToWUSMParking>();
        }

        public int Extract(string CorrelationID, EndpointRunDate _lastRun)
        {
            try
            {
                // extract

                // Set the correlation ID on the provider.
                _mulesoftManager.CorrelationId = CorrelationID;

                var DRAId = _draTaskOptions.TaskID;
                _logger.LogInformation($"{DRAId}, {CorrelationID}, Task: Begin Extract.");

                //  DRA Work Truncate data before run Logic 
                _integrationDatabaseWrapper.TruncateWorkerToWUSMParkingRecords();
                
                //below may not always find a value in the db
                var mulesoftRunHistory = _intDBContext.GetLastRunDateTime(nameof(ProcessWorkerToWUSMParking));
                var DeltaFrom = mulesoftRunHistory.LastRunDateTime == null ? DateTimeOffset.Now.Subtract(TimeSpan.FromDays(1)) : mulesoftRunHistory.LastRunDateTime;

                // [ ===== Worker logic =========]
                validationError = new List<ValidationError>();

                // this is where we eventually call getworkers
                workerCount = ProcessWorkerToWUSMParking(validationError, DeltaFrom);
                //workerCount = 48915;
                return workerCount;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public int TransformData(string CorrelationID)
        {
            try
            {
                //transform
                var DRAId = _draTaskOptions.TaskID;
                _logger.LogInformation($"{DRAId}, {CorrelationID}, Task: Begin Transform.");
                if (workerCount >= 0)
                {

                    ProcessParkingData(CorrelationID, DRAId, validworkerToWUSMParkings);

                    return 1;
                }
                return 0;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public int WriteData(string CorrelationID)
        {
            try
            {
                //Load
                var DRAId = _draTaskOptions.TaskID;
                _logger.LogInformation($"{DRAId}, {CorrelationID}, Task: Begin WriteData.");
                Filesave(validworkerToWUSMParkings);

                // [==== Sent Invalid data to email =======]
                if (validationError.Count > 0)
                {
                    _emailService.SendMessageAsync(validationError).GetAwaiter().GetResult();
                    _logger.LogWarning($"{DRAId}, {CorrelationID}, Finished Processing, Overall Results WARNING: There are {validationError.Count} rows that failed to process");
                    throw new DRAWarningException(new List<string> { $"Finished Processing, Overall Results WARNING: There are {validationError.Count} rows that failed to process" });
                }
                
                return 1;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public bool SendWarningEmail(string CorrelationID)
        {
            try
            {
                var messages = new List<CustomEmailWarningMessageModel>();

                var warningEmailList = new CustomEmailWarningMessageModel()
                {
                    ID = "1",
                    Level = "Warning",
                    Message = "This is a warning message",
                    WhatToDo = "Please fix the issue"
                };

                messages.Add(warningEmailList);

                _emailService.SendMessageAsync(validationError);
                return true;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        private int ProcessWorkerToWUSMParking(List<ValidationError> validationError, DateTimeOffset? LastRunDatetime)
        {
            var workerData = _mulesoftManager.GetAllWorkersAsync(validationError, LastRunDatetime).GetAwaiter().GetResult();
            return workerData;
        }

        private void ProcessParkingData(string CorrelationID, string DRAId, List<WorkerToWUSMParking> validWorkerToWUS)
        {
            const int PAGE_SIZE = 100;

            #region [===== Fetch Mapped WUSMParking data from Integration table and seperate valid and Invalid Data =====]

            var workerCount = _intDBContext.WorkerToWUSMParking.Count();
            if (workerCount <= 0)
            {
                _logger.LogError($"{DRAId}, {CorrelationID}, Worker records not found");
            }

            var totalPages = Math.Floor((workerCount + PAGE_SIZE - 1f) / PAGE_SIZE);

            for (var page = 0; page < totalPages; page++)
            {
                var myParkingData = _intDBContext.WorkerToWUSMParking
                    .Skip(page * PAGE_SIZE)
                    .Take(PAGE_SIZE)
                    .AsNoTracking()
                    .ToList();

                validWorkerToWUS.AddRange(myParkingData.Where(i => i.Status != WorkerToWUSMParkingStatusEnum.ValidationFailed.ToString())

                   .Select(x => new WorkerToWUSMParking
                   {

                       OWRecord = "OW",
                       EmployeeID = x.EmployeeID != null ? (CheckLength(x.EmployeeID.ToString(), 20)) : string.Empty,
                       DriversLicenseExpiredate = x.DriversLicenseExpiredate != null ? (CheckLength(x.DriversLicenseExpiredate.ToString(), 10)) : string.Empty,
                       LegalLastName = x.LegalLastName != null ? (CheckLength(x.LegalLastName.ToString(), 50)) : string.Empty,
                       LegalFirstName = x.LegalFirstName != null ? (CheckLength(x.LegalFirstName.ToString(), 50)) : string.Empty,
                       MiddleName = x.MiddleName != null ? (CheckLength(x.MiddleName.ToString(), 50)) : string.Empty,
                       SuffixName = x.SuffixName != null ? (CheckLength(x.SuffixName.ToString(), 20)) : string.Empty,
                       DOB = x.DOB != null ? (CheckLength(x.DOB.ToString(), 10)) : string.Empty,
                       PersonType = x.PersonType != null ? (CheckLength(x.PersonType.ToString(), 2)) : string.Empty,
                       EmailAddress1 = x.EmailAddress1 != null ? (CheckLength(x.EmailAddress1.ToString(), 50)) : string.Empty,
                       BusinessPhone = x.BusinessPhone != null ? (CheckLength(x.BusinessPhone.ToString(), 13)) : string.Empty,
                       MobilePhone = x.MobilePhone != null ? (CheckLength(x.MobilePhone.ToString(), 13)) : string.Empty,

                       Newline1 = "\r\n",
                       OARecord = "OA",
                       UserDefined1 = x.UserDefined1 != null ? (CheckLength(x.UserDefined1.ToString(), 50)) : string.Empty,
                       UserDefined2 = x.UserDefined2 != null ? (CheckLength(x.UserDefined2.ToString(), 50)) : string.Empty,
                       UserDefined3 = x.UserDefined3 != null ? (CheckLength(x.UserDefined3.ToString(), 50)) : string.Empty,
                       UserDefined4 = x.UserDefined4 != null ? (CheckLength(x.UserDefined4.ToString(), 50)) : string.Empty,
                       UserDefined5 = x.UserDefined5 != null ? (CheckLength(x.UserDefined5.ToString(), 50)) : string.Empty,

                       NewLine2 = "\r\n",
                       ADRecord = "AD",
                       Street = x.Street != null ? (CheckLength(x.Street.ToString(), 50)) : string.Empty,
                       City = x.City != null ? (CheckLength(x.City.ToString(), 20)) : string.Empty,
                       State = x.State != null ? (CheckLength(x.State.ToString(), 2)) : string.Empty,
                       Zip = x.Zip != null ? (CheckLength(x.Zip.ToString(), 10)) : string.Empty,
                       HomePhone = x.HomePhone != null ? (CheckLength(x.HomePhone.ToString(), 13)) : string.Empty,
                       AddressLine2 = x.AddressLine2 != null ? (CheckLength(x.AddressLine2.ToString(), 50)) : string.Empty,


                       NewLine3 = "\r\n",
                       AARecord = "AA",
                       FingerPrintCode = x.FingerPrintCode != null ? (CheckLength(x.FingerPrintCode.ToString(), 20)) : string.Empty,
                       MiscIDType = x.MiscIDType.ToString().Length >= 6 ? (decimal?)Convert.ToDecimal(x.MiscIDType.ToString().Substring(0, 3)) : x.MiscIDType,
                       Employer = x.Employer != null ? (CheckLength(x.Employer.ToString(), 50)) : string.Empty,
                       Occupation = x.Occupation != null ? (CheckLength(x.Occupation.ToString(), 50)) : string.Empty,
                       SchoolName = x.SchoolName != null ? (CheckLength(x.SchoolName.ToString(), 50)) : string.Empty,
                       SID = x.SID != null ? (CheckLength(x.SID.ToString(), 20)) : string.Empty,
                       Newline4 = "\r\n",
                       OSRecord = "OS",
                       Code = "DOH",
                       Description = x.Description != null ? (CheckLength(x.Description.ToString(), 30)) : String.Empty,

                   }).ToList());
            }
            #endregion
        }

        private string CheckLength(string value, int length)
        {
            return value.Length > length ? value.Substring(0, length) : value;
        }

        private void Filesave(List<WorkerToWUSMParking> validlist)
        {
            SerializeToTextFileOptions fileOptions = new SerializeToTextFileOptions
            {
                IncludeHeader = false,
                AppendToExistingFile = false,
                OverwriteExistingFile = true
            };
            string outPutPath = _dRAFileIOOptions.OutputPath;
            string outputFile = _dRAFileIOOptions.OutputFile;

            _fileOutput.SerializeCollectionToTextFile(validlist, outPutPath, outputFile, fileOptions);

        }
    }
}