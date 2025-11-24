using EA.Email;
using EA.Email.Validation;
using EA.FileIO;
using System;
using System.Threading;
using System.Threading.Tasks;
using maxispisdtowd.Data;
using maxispisdtowd.Options;
using maxispisdtowd.Models;
using EA.TaskRunner;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace maxispisdtowd
{
    public class DRA1 : IRunnable
    {
        private readonly ILogger<DRA1> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly IntDBContext _intDbContext;
        private readonly IIntegrationDatabaseWrapper _integrationDatabaseWrapper;
        private readonly IMaximoService _maximoService;
        private readonly IFileOutput<MaxispToWdDestination> _fileOutput;
        private readonly IEmailService _emailService;

        public DRA1(ILogger<DRA1> logger,
                DRATaskOptions draTaskOptions,
                DRAFileIOOptions draFileIOOptions,
                IntDBContext integrationDbContext,
                IIntegrationDatabaseWrapper integrationDatabaseWrapper,
                IMaximoService maximoService, 
                IFileOutput<MaxispToWdDestination> fileOutput,
                IEmailService emailService)
        {
            _draTaskOptions = draTaskOptions;
            _dRAFileIOOptions = draFileIOOptions;
            _intDbContext = integrationDbContext;
            _logger = logger;
            _integrationDatabaseWrapper = integrationDatabaseWrapper;
            _maximoService = maximoService;
            _fileOutput = fileOutput;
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

            // Capture the date for recording method completion here to ensure overlap for next run.
            var startupDateTime = DateTime.UtcNow;

            try
            {
                // *********** RUNTIME PARAMS ************
                // If this DRA uses runtime parameters, access them here. If a param is accessed, it's considered fatal when null. Example:
                //var param = _intDBcontext.GetParameter("sample_key");

                _logger.LogInformation($"{DRAId}, {correlationId}, Task: Begin work");

                // Call methods to execute the DRA here. The "nameof" parameter should be the method you're calling where the method requires a delta or transaction date.
                _intDbContext.GetLastRunDateTime(nameof(RunAsync));

                var currentRunDate = DateTime.UtcNow;

                // You don't want to write a lot of code here. You can add more methods to this class as needed to break out the DRA into a simple set of steps. 
                // Get data
                // Perform ETL
                // Transfer data/send e-mail

                _integrationDatabaseWrapper.TruncateMaxispToWdSourceRecords();

                var runHistory = _intDbContext.GetLastRunDateTime(nameof(RunAsync));

                if (runHistory.LastRunDateTime == null)
                {
                    throw new InvalidOperationException("Missing Last Run Date");
                }

                _maximoService.CorrelationId = correlationId;

                //  [===== Process Members Logic =========]
                List<ValidationError> validationError = new List<ValidationError>();
                List<MaxispToWdSource> sourceList = ProcessWOFromMaximo(validationError, runHistory.LastRunDateTime);

                if (sourceList.Count > 0)
                {
                    #region [ ===== Validate Workers Logic =========]
                    List<MaxispToWdDestination> validList = ProcessMembers(validationError, sourceList);


                    #region [==== Writing  data to Integration database =======]

                    _integrationDatabaseWrapper.InsertMaximoData(sourceList);
                    _logger.LogInformation($"{ DRAId}, {correlationId}, Task: Completed Inserting {sourceList.Count} Rows");
                    #endregion

                    #region Load [==== Save Valid List to File =======]
                    if (validList.Count > 0)
                    {
                        Filesave(validList);
                    }
                    #endregion

                    #region [====== Add Record to EndpointRunDates table ======]
                    _intDbContext.AddLastRunDate(correlationId, nameof(ProcessMembers), currentRunDate);
                    #endregion

                    #region [==== Sent Invalid data to email =======]

                    if (validationError.Count > 0)
                    {
                            _emailService.SendMessageAsync(validationError).GetAwaiter().GetResult();
                            //_logger.LogWarning(LogMessageFormatter($"{DRAId}, {correlationId},Task: Finished Processing, Overall Results WARNING: There are {validationError.Count} rows that failed to process"));
                            throw new DRAWarningException(new List<string> { $"Finished Processing, Overall Results WARNING: There are {validationError.Count} rows that failed to process" });
                    }
                    #endregion
                }
                #endregion
            

                
                cancellationToken.ThrowIfCancellationRequested();

                // Record the successful completion of the method call. Use startup date/time to ensure overlap in future method calls.
                _intDbContext.AddLastRunDate(correlationId, nameof(RunAsync), startupDateTime);

                _logger.LogInformation($"{DRAId}, {correlationId}, Task: End work");
            }
            catch (TaskCanceledException)
            {
                _logger.LogWarning($"{DRAId}, {correlationId}, Task: Canceled");

                return Task.FromCanceled(cancellationToken);
            }
            catch (Exception e)
            {
                var outerMessage = e?.Message ?? string.Empty;
                var innerMessage = e?.InnerException?.Message ?? string.Empty;

                var errorMessage = $"Task: Failed Work, Exception: {outerMessage}, InnerException: {innerMessage}";

                _logger.LogError($"{DRAId}, {correlationId}, {errorMessage}");

                return Task.FromException(e);
            }
            finally
            {
                // ======= Save Last Runs for All Endpoints =======
                _intDbContext.SaveChangesAsync(cancellationToken)
                    .GetAwaiter()
                    .GetResult();
            }
            return Task.CompletedTask;
        }

        private List<MaxispToWdSource> ProcessWOFromMaximo(List<ValidationError> validationError, DateTimeOffset? LastRunDatetime)
        {
            var workOrdersData = _maximoService.ProcessWOFromMaximoAsync(validationError, LastRunDatetime).GetAwaiter().GetResult();
            return workOrdersData;
        }

        private List<MaxispToWdDestination> ProcessMembers(List<ValidationError> validationError, List<MaxispToWdSource> sourceList)
        {
             var workOrdersData = _maximoService.ProcessMembers(validationError, sourceList);
            return workOrdersData;
        }

        private void Filesave(List<MaxispToWdDestination> validlisttofile)
        {
            SerializeToTextFileOptions fileOptions = new SerializeToTextFileOptions
            {
                Separator = "|",
                IncludeHeader = true,
                AppendToExistingFile = false,
                OverwriteExistingFile = true,

            };
            string outPutPath = _dRAFileIOOptions.OutputPath;
            string outputFile = _dRAFileIOOptions.OutputFile;

            _fileOutput.SerializeCollectionToTextFile(validlisttofile, outPutPath, outputFile, fileOptions);
        }

    }
}
