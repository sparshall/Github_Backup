using archtowdloc.Data;
using archtowdloc.Options;
using archtowdloc.Services;
using EA.TaskRunner;
using Microsoft.Extensions.Options;

namespace archtowdloc
{
    public class DRA1 : IRunnable
    {

        private readonly ILogger<DRA1> _logger;
        private readonly DRATaskOptions _dRATaskOptions;
        private readonly IProcessData _processData;
        private readonly IntDbContext _intDbContext;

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
                    _logger.LogInformation($"{DRAId}, {correlationId}, Task: Last Run" + _lastRun);

                    // Perform ETL
                    await _processData.ExtractAsync(correlationId);
                    // _processData.TransformData(correlationId); 
                    _logger.LogInformation($"{DRAId}, {correlationId}, Task: Extract Data");

                    _processData.WriteData(correlationId);
                    // _processData.SendWarningEmail(correlationId);
                    _logger.LogInformation($"{DRAId}, {correlationId}, Task: Write Data");

                    cancellationToken.ThrowIfCancellationRequested();

                    // Record the successful completion of the method call. Use startup date/time to ensure overlap in future method calls.
                    _intDbContext.AddLastRunDate(correlationId, nameof(RunAsync), startupDateTime);

                    // Don't forget to save
                    _intDbContext.SaveChanges();

                    _logger.LogInformation($"{DRAId}, {correlationId}, Task: End work");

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