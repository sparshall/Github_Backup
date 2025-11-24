using System;
using System.Threading;
using System.Threading.Tasks;
using sispeopletoatrium.Data;
using sispeopletoatrium.Options;
using EA.TaskRunner;
using Microsoft.Extensions.Logging;

namespace sispeopletoatrium
{
    public class DRA1 : IRunnable
    {
        private readonly ILogger<DRA1> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly IntDBContext _intDbContext;
        private readonly IProcessData _processData;

        public DRA1(
            ILogger<DRA1> logger, 
            DRATaskOptions draTaskOptions, 
            IntDBContext integrationDbContext, 
            SisDBContext sisDBContext,
            IProcessData processData
            )
        {
            _draTaskOptions = draTaskOptions;
            _intDbContext = integrationDbContext;
            _processData = processData;
            _logger = logger;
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
                var lastRunDate = _intDbContext.GetLastRunDateTime(nameof(RunAsync));

                // **************************************************
                // DRA execution
                // **************************************************
                Task.Run(async () =>
                {
                    bool doExtract = _intDbContext.GetParameter<bool>("doExtract", "true");
                    bool doTransform = _intDbContext.GetParameter<bool>("doTransform", "true");
                    bool doLoad = _intDbContext.GetParameter<bool>("doLoad", "true");
                    bool doSendEmail = _intDbContext.GetParameter<bool>("doSendEmail", "true");

                    if (doExtract) await extractAsync();
                    if (doTransform) await transformAsync();
                    if (doLoad) await loadAsync();
                    if (doSendEmail) await sendEmailAsync();
                    return;

                    async Task extractAsync()
                    {
                        var extractCount = await _processData.ExtractAsync(DRAId, correlationId, startupDateTime);
                        _logger.LogInformation($"{DRAId}, {correlationId}, Extracted {extractCount} people from the delta and inserted them into the working set.");
                    }

                    async Task transformAsync()
                    {
                        var transformCount = await _processData.TransformAsync(DRAId, correlationId, startupDateTime);
                        _logger.LogInformation($"{DRAId}, {correlationId}, Transformed {transformCount} people in the working set.");
                    }
                    
                    async Task loadAsync()
                    {
                        var loadCount = await _processData.LoadAsync(DRAId, correlationId, startupDateTime);
                        _logger.LogInformation($"{DRAId}, {correlationId}, Loaded {loadCount} people from the working set to Atrium.");
                    }

                    async Task sendEmailAsync()
                    {
                        var emailsent = await _processData.SendWarningEmailAsync(DRAId, correlationId, startupDateTime);
                        if (emailsent) _logger.LogInformation($"{DRAId}, {correlationId}, Email sent");
                        else _logger.LogWarning($"{DRAId}, {correlationId}, Email not sent");
                    }

                }).Wait();

                // **************************************************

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
            return Task.CompletedTask;
        }
    }
}
