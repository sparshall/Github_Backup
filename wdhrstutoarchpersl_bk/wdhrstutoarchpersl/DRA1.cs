using wdhrstutoarchpersl.Data;
using wdhrstutoarchpersl.Options;
using wdhrstutoarchpersl.Services;
using EA.TaskRunner;
using Microsoft.Extensions.Options;
using EA.TaskRunner.Exceptions;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.Extensions.Logging;
using System;


namespace wdhrstutoarchpersl
{
    public class DRA1 : IRunnable
    {

        private readonly ILogger<DRA1> _logger;
        private readonly DRATaskOptions _dRATaskOptions;
        private readonly IProcessData _processData;
        private readonly IntDbContext _intDbContext;
       // private int validationErrorCount = 0;

        public DRA1(ILogger<DRA1> logger, IOptions<DRATaskOptions> dRATaskOptions, IProcessData processData, IntDbContext context)
        {
            _logger = logger;
            _processData = processData;
            _dRATaskOptions = dRATaskOptions.Value;
            _intDbContext = context;
        }


        public Task RunAsync(ITask currentTask, CancellationToken cancellationToken = default)
        {
            var correlationId = currentTask.TaskStatus?.LastRunId;
            if (string.IsNullOrEmpty(correlationId))
            {
                return Task.FromException(new ArgumentNullException(nameof(correlationId), "Correlation ID is required."));
            }

            var DRAId = _dRATaskOptions.TaskID;

            // Capture the date for recording method completion here to ensure overlap for next run.
            var startupDateTime = DateTime.UtcNow;

            try
            {

               Task.Run(async () =>
                {

                    // *********** RUNTIME PARAMS ************
                    // If this DRA uses runtime parameters, access them here. If a param is accessed, it's considered fatal when null. Example:
                    //var param = _intDBcontext.GetParameter("sample_key");

                    _logger.LogInformation($"{DRAId}, {correlationId}, Task: Begin work");

                // Call methods to execute the DRA here. The "nameof" parameter should be the method you're calling where the method requires a delta or transaction date.
                var _lastRun = _intDbContext.GetLastRunDateTime(nameof(RunAsync));

                // Perform ETL
                _logger.LogInformation($"{DRAId}, {correlationId}, Task: Begin Worker Extract");
                 _processData.ExtractWorker(correlationId);
                _logger.LogInformation($"{DRAId}, {correlationId}, Task: Finished Worker Extract");
                _logger.LogInformation($"{DRAId}, {correlationId}, Task: Begin Student Extract");
                 _processData.ExtractStudent(correlationId);
                _logger.LogInformation($"{DRAId}, {correlationId}, Task: Finished Student Extract");
                
                    
                _logger.LogInformation($"{DRAId}, {correlationId}, Task: Begin transform");
                _processData.TransformData(correlationId);
                _logger.LogInformation($"{DRAId}, {correlationId}, Task: Finished transform");
                _logger.LogInformation($"{DRAId}, {correlationId}, Task: Begin writedata");
                _processData.WriteData(correlationId);
                _logger.LogInformation($"{DRAId}, {correlationId}, Task: finish writedata");
                _logger.LogInformation($"{DRAId}, {correlationId}, Task: Begin send warning email");
                _processData.SendWarningEmail(correlationId);
                _logger.LogInformation($"{DRAId}, {correlationId}, Task: finish send warning email");

                cancellationToken.ThrowIfCancellationRequested();

                // Record the successful completion of the method call. Use startup date/time to ensure overlap in future method calls.
                 _intDbContext.AddLastRunDate(correlationId, nameof(RunAsync), startupDateTime);

                // Don't forget to save
                 _intDbContext.SaveChanges();

                _logger.LogInformation($"{DRAId}, {correlationId}, Task: End work");

                #region [==== Having already sent Invalid data to email, throw DRAWarningException here so that last rundate has a chance to be added. =======]
                //if (validationErrorCount > 0)
                //{
                //    throw new DRAWarningException(new List<string> { $"Finished Processing, Overall Results WARNING: There are {validationErrorCount} rows that failed to process" });
                //}
                    #endregion

                }, cancellationToken).Wait(cancellationToken);//for task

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

                if (e != null) return Task.FromException(e);
                return Task.FromException(new InvalidOperationException("Unknown exception"));
            }
            return Task.CompletedTask;
        }


    }

}