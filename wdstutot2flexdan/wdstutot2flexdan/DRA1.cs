using wdstutot2flexdan.Data;
using wdstutot2flexdan.Options;
using wdstutot2flexdan.Services;
using EA.TaskRunner;
using Microsoft.Extensions.Options;

namespace wdstutot2flexdan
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
                //System.Threading.Thread.Sleep(30000); // 30 second delay

                // Call methods to execute the DRA here. The "nameof" parameter should be the method you're calling where the method requires a delta or transaction date.
                var _lastRun = _intDbContext.GetLastRunDateTime(nameof(RunAsync));

                    // Perform ETL
                    _logger.LogInformation($"{DRAId}, {correlationId}, Task: Begin Extract");
                    _processData.Extract(correlationId);
                    _logger.LogInformation($"{DRAId}, {correlationId}, Task: Finished Extract");
                    _logger.LogInformation($"{DRAId}, {correlationId}, Task: Begin transform");
                    _processData.TransformData(correlationId);
                    _logger.LogInformation($"{DRAId}, {correlationId}, Task: Finished transform");
                    _logger.LogInformation($"{DRAId}, {correlationId}, Task: Begin writedata");
                    _processData.WriteData(correlationId);
                    _logger.LogInformation($"{DRAId}, {correlationId}, Task: finish writedata");
                    _logger.LogInformation($"{DRAId}, {correlationId}, Task: Begin send warning email");
                    _processData.SendWarningEmail(correlationId);
                    _logger.LogInformation($"{DRAId}, {correlationId}, Task: finish send warning email");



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

                return Task.FromException(e);
            }
            return Task.CompletedTask;
        }
    }

}