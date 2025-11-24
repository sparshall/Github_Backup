using EA.Email;
using EA.Email.Validation;
using EA.FileIO;
using EA.TaskRunner;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using wdwrktowusmprk.Data;
using wdwrktowusmprk.Models;

using wdwrktowusmprk.Options;

namespace wdwrktowusmprk
{
    public class DRA1 : IRunnable
    {
        private readonly ILogger<DRA1> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly IntDBContext _intDBContext;
        private readonly IIntegrationDatabaseWrapper _integrationDatabaseWrapper;
        private readonly IMulesoftManager _mulesoftManager;
        private readonly IFileOutput<WorkerToWUSMParking> _fileOutput;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly IEmailService _emailService;

        public DRA1(ILogger<DRA1> logger,
            DRATaskOptions draTaskOptions,
            IntDBContext intDBcontext,
            IIntegrationDatabaseWrapper integrationDatabaseWrapper,
            IMulesoftManager mulesoftManager,
            IFileOutput<WorkerToWUSMParking> fileOutput,
            DRAFileIOOptions draFileIOOptions,
            IEmailService emailService
           )
        {
            _draTaskOptions = draTaskOptions;
            _intDBContext = intDBcontext;
            _logger = logger;
            _integrationDatabaseWrapper = integrationDatabaseWrapper;
            _mulesoftManager = mulesoftManager;
            _fileOutput = fileOutput;
            _dRAFileIOOptions = draFileIOOptions;
            _emailService = emailService;
        }

        public Task RunAsync(ITask currentTask, CancellationToken cancellationToken)
        {
            var correlationId = currentTask.TaskStatus?.LastRunId;
            if (string.IsNullOrEmpty(correlationId))
            {
                return Task.FromException(new ArgumentNullException(nameof(correlationId), "Correlation ID is required."));
            }

            var DRAId = _draTaskOptions.TaskID;
            string LogMessageFormatter(string message) => $"{DRAId}, {correlationId}, {message}";
            var currentRunDate = DateTime.UtcNow;

            // Set the correlation ID on the provider.
            _mulesoftManager.CorrelationId = correlationId;

            try
            {
                _logger.LogInformation($"{DRAId}, {correlationId}, Task: Begin work");

                #region [ ===== DRA Work Truncate data before run Logic ======]
                _integrationDatabaseWrapper.TruncateWorkerToWUSMParkingRecords();
                #endregion

                var mulesoftRunHistory = _intDBContext.GetLastRunDateTime(nameof(ProcessWorkerToWUSMParking));

                #region [ ===== Worker logic =========]
                List<ValidationError> validationError = new List<ValidationError>();
                int workerData = ProcessWorkerToWUSMParking(validationError, mulesoftRunHistory.LastRunDateTime);

                if (workerData >= 0)
                {
                    List<WorkerToWUSMParking> validworkerToWUSMParkings = new List<WorkerToWUSMParking>();

                    ProcessParkingData(correlationId, DRAId, validworkerToWUSMParkings);

                    #region [==== Generate valid data flat file =======]

                    Filesave(validworkerToWUSMParkings);

                    #endregion

                    #region [====== Add Record to History table ======]

                    _intDBContext.AddLastRunDate(correlationId, nameof(ProcessWorkerToWUSMParking), currentRunDate);
                    #endregion

                    #region [==== Sent Invalid data to email =======]
                    if (validationError.Count > 0)
                    {
                        _emailService.SendMessageAsync(validationError).GetAwaiter().GetResult();
                        _logger.LogWarning(LogMessageFormatter($"{DRAId}, {correlationId}, Finished Processing, Overall Results WARNING: There are {validationError.Count} rows that failed to process"));
                        throw new DRAWarningException(new List<string> { $"Finished Processing, Overall Results WARNING: There are {validationError.Count} rows that failed to process" });
                    }
                    #endregion
                }
                else
                { 
                    _logger.LogError($"{DRAId}, {correlationId}, Task: Data from Worker");
                    _emailService.SendMessageAsync("Error While getting Workers data from mulesoft stopped");
                    return Task.FromException(new Exception("Error While getting Workers data from mulesoft"));
                }
                #endregion

                cancellationToken.ThrowIfCancellationRequested();

                _logger.LogInformation($"{DRAId}, {correlationId}, Task: End work");
            }
            catch (TaskCanceledException)
            {
                _logger.LogError($"{DRAId}, {correlationId}, Task: Cancelled");

                return Task.FromCanceled(cancellationToken);
            }
            catch (Exception e)
            {
                _logger.LogError($"{DRAId}, {correlationId}, Task: Failed Work");

                var es = e?.ToString();
                var ein = e?.InnerException?.ToString() ?? "";

                if (es == null) es = "";

                var errorMessage = "Exception: " + es + "InnerException: " + ein;

                _logger.LogError($"{DRAId}, {correlationId}, {errorMessage}, {es}, {ein}");
                _logger.LogError($"{DRAId}, {correlationId}, Task: Exit task");

                return Task.FromException(e);
            }
            finally
            {
                // ======= Save Last Runs for All Endpoints =======
                _intDBContext.SaveChangesAsync(cancellationToken)
                    .GetAwaiter()
                    .GetResult();
            }
            return Task.CompletedTask;
        }

        #region[=============== Validation Logic============]
        private void ProcessParkingData(string correlationId, string DRAId, List<WorkerToWUSMParking> validWorkerToWUS)
        {
            const int PAGE_SIZE = 100;

            #region [===== Fetch Mapped WUSMParking data from Integration table and seperate valid and Invalid Data =====]

            var workerCount = _intDBContext.WorkerToWUSMParking.Count();
            if (workerCount <= 0)
            {
                _logger.LogError($"{DRAId}, {correlationId}, Worker records not found");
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
        #endregion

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
            string outPutPath = _dRAFileIOOptions.OutPutPath;
            string outputFile = _dRAFileIOOptions.OutPutFile;

            _fileOutput.SerializeCollectionToTextFile(validlist, outPutPath, outputFile, fileOptions);

        }
        private int ProcessWorkerToWUSMParking(List<ValidationError> validationError, DateTimeOffset? LastRunDatetime)
        {
            var workerData = _mulesoftManager.GetAllWorkersAsync(validationError, LastRunDatetime).GetAwaiter().GetResult();
            return workerData;
        }
    }
}