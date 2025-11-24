using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using archtopmwloc.Data;
using archtopmwloc.Models;
using archtopmwloc.Options;
using EA.Email;
using EA.Email.Validation;
using EA.TaskRunner;
using Microsoft.Extensions.Logging;

namespace archtopmwloc
{
    public class DRA1 : IRunnable
    {
        private readonly ILogger<DRA1> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly IEmailService _emailService;
        private readonly ILocationManager _locationManager;
        private readonly IntegrationContext _integrationDbContext;
        private readonly IPMWebManager _pmwebmanager;
        private readonly IIntegrationDatabaseWrapper _integrationDatabaseWrapper;

        public DRA1(ILogger<DRA1> logger, DRATaskOptions draTaskOptions,
            IEmailService emailService,
            ILocationManager locationManager,
            IntegrationContext integrationDbContext,
            IIntegrationDatabaseWrapper integrationDatabaseWrapper,
            IPMWebManager pmwebmanager)
        {
            _draTaskOptions = draTaskOptions;
            _emailService = emailService;
            _locationManager = locationManager;
            _integrationDbContext = integrationDbContext;
            _logger = logger;
            _integrationDatabaseWrapper = integrationDatabaseWrapper;
            _pmwebmanager = pmwebmanager;
        }

        public Task RunAsync(ITask currentTask, CancellationToken cancellationToken)
        {
            var correlationId = currentTask.TaskStatus?.LastRunId;
            if (string.IsNullOrEmpty(correlationId))
            {
                return Task.FromException(new ArgumentNullException(nameof(correlationId), "Correlation ID is required."));
            }

            var DRAId = _draTaskOptions.TaskID;
            _locationManager.CorrelationId = correlationId;
            string LogMessageFormatter(string message) => $"{DRAId}, {correlationId}, {message}";

            try
            {
                _logger.LogInformation($"{DRAId}, {correlationId}, Task: Begin work");

                #region [ ============= Truncate Building and Floor before run Logic ===========]
                 _integrationDatabaseWrapper.TruncateMuleBuildingRecords();             
                 _integrationDatabaseWrapper.TruncateMuleFloorRecords();
                #endregion

                List<ValidationError> validationError = new List<ValidationError>();
                #region [ ================== Get Location (Building and Floor From Mulesoft) logic ==================]

                var locationResponseVal = _locationManager.GetAllLocationAsync().GetAwaiter().GetResult();

                #endregion
                #region [================ Get Building valid  data and invalid data ================]

                List<MuleBuildingToDRABulding> validBuildingData = _locationManager.GetAllBuilding(validationError);

                #endregion

                #region [================== Check Building Service Alive from PMWeb ====================]
                var isBuildingServiceAlive = _pmwebmanager.CheckBuildingServiceAlive();

                if (isBuildingServiceAlive)
                {
                    #region [ ============== Send Valid Building records to PMWeb  ============]

                    for (int i = 0; i < validBuildingData.Count; i++)
                    {
                        if (validBuildingData[i].Status != MulsoftLocationToPMWebStatusEnum.ValidationFailed.ToString())
                            _pmwebmanager.ProcessBuildingAsync(validBuildingData[i], validationError).GetAwaiter().GetResult();
                    }
                    #endregion
                }
                else
                {
                    _logger.LogError($"{DRAId}, {correlationId}, Task: Unable to reach Building Service");
                    return Task.FromException(new Exception("Unable to reach Building Service"));
                }

                #endregion

                #region [================ Get Floor valid data and invalid data ====================]
                List<MuleFloorToDRAFloor> validFloorData = _locationManager.GetAllFloors(validationError);

                #endregion

                #region [================== Check Floor Service Alive from PMWeb ====================]
                var isFloorServiceAlive = _pmwebmanager.CheckFloorServiceAlive();
                if (isFloorServiceAlive)
                {
                    #region [ ============== Send Valid Floor records to PMWeb  ============]

                    for (int i = 0; i < validFloorData.Count; i++)
                    {
                        if (validFloorData[i].Status != MulsoftLocationToPMWebStatusEnum.ValidationFailed.ToString())
                            _pmwebmanager.ProcessFloorAsync(validFloorData[i], validationError).GetAwaiter().GetResult();
                    }
                    #endregion
                }
                else
                {
                    _logger.LogError($"{DRAId}, {correlationId}, Task: Unable to reach Floor Service");
                    return Task.FromException(new Exception("Unable to reach Floor Service"));
                }

                #endregion

                #region [============= Valid Building records Insert to Integration database ==========]
                _integrationDatabaseWrapper.InsertBuildingData(validBuildingData);
                _logger.LogInformation($"{ DRAId}, { correlationId}, Task: Completed Processing of PMWeb Building Records. Inserting {validBuildingData.Count} Rows Now");

                #endregion

                #region [===============  Floor records Insert to Integration database ===============]
                _integrationDatabaseWrapper.InsertFloorData(validFloorData);
                _logger.LogInformation($"{ DRAId}, { correlationId}, Task: Completed Processing of PMWeb Floor Records. Inserting {validFloorData.Count} Rows Now");

                #endregion

                #region [========================== Send Email For InvalidData =======================]
                if (validationError.Count > 0)
                {
                    _emailService.SendMessageAsync(validationError).GetAwaiter().GetResult();
                    _logger.LogWarning(LogMessageFormatter($"{DRAId}, {correlationId},Task: Finished Processing, Overall Results WARNING: There are {validationError.Count} rows that failed to process"));
                    throw new DRAWarningException(new List<string> { $"Finished Processing, Overall Results WARNING: There are {validationError.Count} rows that failed to process" });
                }
                #endregion

                cancellationToken.ThrowIfCancellationRequested();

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
                _integrationDbContext.SaveChangesAsync(cancellationToken)
                    .GetAwaiter()
                    .GetResult();
            }
            return Task.CompletedTask;
        }
    }
}
