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
using EA.Mulesoft.Models.Domain;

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
            validationError = new List<ValidationError>();
        }

        public int ExtractData(string CorrelationID, EndpointRunDate _lastRun)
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
                    const int V = 1;
                    return V;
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
                    Message = $" {CorrelationID}, Task: Completed Processing of worker Records. Inserting {workerCount} Rows Now",
                    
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
            const int PAGE_SIZE = 250;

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

               validWorkerToWUS.AddRange(myParkingData.Where(i => i.AlternateId != WorkerToWUSMParkingStatusEnum.ValidationFailed.ToString())

                   .Select(x => new WorkerToWUSMParking
                   {
                       FirstName = x.FirstName,                      
                       LastName = x.LastName ,                       
                       MiddleName = x.MiddleName ,
                       Suffix = x.Suffix  ,                      
                       LocalId = x.LocalId ,
                       PersonType1 = x.PersonType1 ,
                       PersonType2= x.PersonType2 ,
                       AlternateId = x.AlternateId,
                       DriversLicense = string.Empty ,
                       Dl_State = string.Empty ,                      
                       DOB = x.DOB ,
                       FirstAddress1 = x.FirstAddress1 ,
                       FirstAddress2 = x.FirstAddress2 ,
                       FirstCity = x.FirstCity  ,
                       FirstState = x.FirstState  ,
                       FirstZip = x.FirstZip  , 

                       MobilePhoneNumber = x.MobilePhoneNumber  ,
                       HomePhoneNumber = x.HomePhoneNumber  ,
                       BusinessPhoneNumber = x.BusinessPhoneNumber  ,
                       BusinessExt = string.Empty ,
                       UserDefined1 = x.UserDefined1  ,
                       UserDefined2 = x.UserDefined2   ,
                       UserDefined3 = x.UserDefined3   ,                      
                      UserDefined4 = x.UserDefined4  ,
                       UserDefined5 = x.UserDefined5  ,
                       Email1 = x.Email1 ,
                       Email2 = x.Email2 ,
                       Email3 = string.Empty ,
                       PersonStatus1 = x.PersonStatus1
                   }).ToList());
            }
            #endregion
        }
        private void Filesave(List<WorkerToWUSMParking> validlist)
        {
            SerializeToTextFileOptions fileOptions = new SerializeToTextFileOptions
            {
                IncludeHeader = true,
                AppendToExistingFile = false,
                OverwriteExistingFile = true,
                Separator = ","
            };
            string outPutPath = _dRAFileIOOptions.OutputPath;
            string outputFile = _dRAFileIOOptions.OutputFile;

             _fileOutput.SerializeCollectionToTextFile(validlist, outPutPath, outputFile, fileOptions);

        }
        public async Task<bool> SendWarningEmailAsync(string CorrelationID)
        {
            try
            {
                if (validationError?.Count > 0)
                    await _emailService.SendMessageAsync(validationError);
                return true;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }
    }
}