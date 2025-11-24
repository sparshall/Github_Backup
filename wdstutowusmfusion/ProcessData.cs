using wdstutowusmfusion.Data;
using wdstutowusmfusion.Models;
using wdstutowusmfusion.Options;
using EA.Email;
using EA.Mulesoft;
using EA.Mulesoft.Models;
using EA.Mulesoft.Providers;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using EA.FileIO;

namespace wdstutowusmfusion.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly ICustomEmailObjects<CustomEmailWarningMessageModel> _emailService;
        private readonly IFileOutput<WUSMFusionMembership> _fileOutput;
        private readonly IMulesoftManager _mulesoftManager;
        private readonly ICAPApiService _capApi;
        private readonly IntDbContext _intDbContext;
        private IntKeyAcademicPeriodResult capApiResult;


        //private readonly IDemographicsTransformer _demographicsTransformer;

        public ProcessData(ILogger<ProcessData> logger,
                IOptions<DRATaskOptions> dRATaskOptions,
                IOptions<DRAFileIOOptions> draFileIOOptions,
            ICustomEmailObjects<CustomEmailWarningMessageModel> emailService,
            IFileOutput<WUSMFusionMembership> fileOutput,
            IMulesoftManager mulesoftManager,
            ICAPApiService capApi,
            //IDemographicsTransformer demographicsTransformer,
            IntDbContext intDbContext
            )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value;
            _emailService = emailService;
            _mulesoftManager = mulesoftManager;
            _fileOutput = fileOutput;
            _capApi = capApi;
            _intDbContext = intDbContext;
            //_demographicsTransformer = demographicsTransformer;
            
        }


        public async Task<int> ExtractAsync(string CorrelationID)
        {
            _mulesoftManager.correlationId = CorrelationID;
            try
            {

                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Starting Student");
                var currentDateTimeForLastUpdate = DateTime.UtcNow;

                var students = await _mulesoftManager.GetAllStudentsAsync();
                if (students < 1)
                    throw new Exception($"Nothing returned from GetAllStudents mulesoft endpoint; return value was {students}");
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Finished student");
                return students;

                /*var capApiResult = _capApi.GetIntKeyAcademicPeriodsAsync(CorrelationID, "wdstutowusmfusion").Result;

                if (capApiResult == null || capApiResult.Results.IsNullOrEmpty())
                    throw new Exception($"Nothing returned from GetAllStudents mulesoft endpoint; return value was {capApiResult}");

                return capApiResult.RowCount;*/
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }

        }

        //public Task<int> GetCapApiAsync(string CorrelationID, IntKeyAcademicPeriodResult capApiResult)
        //{ 
        //    IntKeyAcademicPeriodResult capApiResult1 = GetCapApiResult();
        //    return GetCapApiAsync(
        //    CorrelationID,
        //    capApiResult: capApiResult1);


        //}


        public IntKeyAcademicPeriodResult GetCapApiResult()
        {
            return capApiResult;
        }

        public IntKeyAcademicPeriodResult? GetCapApiResult(string CorrelationID)
        {
            return _capApi.GetIntKeyAcademicPeriodsAsync(CorrelationID, "ACMEMB").Result;
        }

        public Task<int> GetCapApiAsync(
            string CorrelationID,           
            IntKeyAcademicPeriodResult capApiResult)
        {
            if (string.IsNullOrEmpty(CorrelationID))
            {
                throw new ArgumentException($"'{nameof(CorrelationID)}' cannot be null or empty.", nameof(CorrelationID));
            }

            if (capApiResult is null)
            {
                throw new ArgumentNullException(nameof(capApiResult));
            }

            if (capApiResult != null && !capApiResult.Results.IsNullOrEmpty())
            {
                Func<IntKeyAcademicPeriod, AcademicPeriodRow> selector = x =>
                     {
                         AcademicPeriodRow academicPeriodRow = new AcademicPeriodRow()
                           {
                             IntegrationKeyId = x.IntegrationKeyId,
                              AcademicPeriodId = x.AcademicPeriodId,
                               StartDate = ToDateTimeOffset(x.Start_Date),
                                EndDate = ToDateTimeOffset(x.End_Date)
                            };
                                            return academicPeriodRow;
                                        };
                return Task.FromResult(capApiResult.Results.Count);
            }

            // throw new Exception($"Nothing returned from GetAllStudents mulesoft endpoint; return value was {capApiResult}");
            return Task.FromResult<int>(capApiResult.RowCount);

        }

        DateTimeOffset ToDateTimeOffset(DateOnly date) =>
            new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeZoneInfo.Local.GetUtcOffset(date.ToDateTime(TimeOnly.MinValue)));


        public bool SendWarningEmail(string CorrelationID)
        {
            try
            {
                var messages = new List<CustomEmailWarningMessageModel>();

                var warningEmailList = new CustomEmailWarningMessageModel() 
                    {   ID = "1", 
                        Level="Warning" , 
                        Message="This is a warning message",
                        WhatToDo="Please fix the issue"
                    };

                messages.Add(warningEmailList);

                _emailService.SendCustomListAsync(messages);
                return true;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public int TransformData(string correlationId) //FIX
        {
            try
            {
                //_logger.LogInformation($"{_taskId}, {correlationId}, Transform - Starting...");

                //var transformWarnings = _demographicsTransformer.Transform(correlationId).GetAwaiter().GetResult();
                //if (!transformWarnings.IsNullOrEmpty()) Warnings.AddRange(transformWarnings);

                //_logger.LogInformation($"{_taskId}, {correlationId}, Transform - Finished with '{Warnings.Count}' warnings");
                return 1;
            }
            catch (Exception ex)
            {
                //_logger.LogError($"{_taskId}, {correlationId}, Transform - Failed: {ex.Message}");
                throw;
            }
        }

        /*public async Task<List<CustomEmailWarningMessageModel>> WriteData(string CorrelationID)
        {
            try
            {
                var messages = new List<CustomEmailWarningMessageModel>();

                // these are a prerequisite for other services and must be completed first.
                messages.AddRange(await _aCStudentEligibleService.ReplicateACStudentEligibleAsync());

                // these may be executed in parallel
                var wupeopleidXrefServiceTask = _wupeopleidXrefService.ReplicateWupeopleidXrefAsync();
                Task.WaitAll(
                    wupeopleidXrefServiceTask
                    );

                // collect the results
                messages.AddRange(wupeopleidXrefServiceTask.Result);

                return messages;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }*/

        public int WriteData(string CorrelationID)
        {
            try
            {
                //throw new NotImplementedException();
                SerializeToTextFileOptions fileOptions = new()
                {
                    Separator = "|",
                    IncludeHeader = true,
                    AppendToExistingFile = false,
                    OverwriteExistingFile = true
                };

                string outPutPath = _dRAFileIOOptions.OutputPath;
                string filename = _dRAFileIOOptions.OutputFile;

                //_demographicsFileOutput.SerializeCollectionToTextFile(studentMembership, outPutPath, filename, fileOptions);

                var rows = _intDbContext.WUSMFusionMembership;

                _fileOutput.SerializeCollectionToTextFile(rows, outPutPath, filename, fileOptions);

                return 1;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public Task<int> GetCapApiAsync(string CorrelationID)
        {
            throw new NotImplementedException();
        }
    }
}