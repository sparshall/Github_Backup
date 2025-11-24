using System;
using System.Threading;
using System.Threading.Tasks;
using atrpaydedctowdpay.Data;
using atrpaydedctowdpay.Models;
using atrpaydedctowdpay.Options;
using atrpaydedctowdpay.Services;
using EA.FileIO;
using EA.TaskRunner;
using Microsoft.Extensions.Logging;

namespace atrpaydedctowdpay
{
    public class DRA1 : IRunnable
    {
        private readonly ILogger<DRA1> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly IntDBContext _intDbContext;
        private readonly IProcessData _processData;

        public DRA1(ILogger<DRA1> logger, DRATaskOptions draTaskOptions, DRAFileIOOptions draFileIOOptions, IntDBContext integrationDbContext, IProcessData processData)
        {
            _draTaskOptions = draTaskOptions;
            _dRAFileIOOptions = draFileIOOptions;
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
                _intDbContext.GetLastRunDateTime(nameof(RunAsync));

                extract();
                transform();
                load();
                sendEmail();

                void extract()
                {
                    var extractCount = _processData.Extract(DRAId, correlationId, startupDateTime);
                    _logger.LogInformation($"{DRAId}, {correlationId}, Extracted {extractCount} records from the input file and inserted them into the working set.");
                }

                void transform()
                {
                    var transformCount = _processData.TransformData(DRAId, correlationId, startupDateTime);
                    _logger.LogInformation($"{DRAId}, {correlationId}, Transformed {transformCount} input records in the working set.");
                }

                void load()
                {
                    var loadCount = _processData.WriteData(DRAId, correlationId, startupDateTime);
                    _logger.LogInformation($"{DRAId}, {correlationId}, Loaded {loadCount} output records from the working set.");
                }

                void sendEmail()
                {
                    var emailsent = _processData.SendWarningEmail(DRAId, correlationId, startupDateTime);
                    if (emailsent) _logger.LogInformation($"{DRAId}, {correlationId}, Email sent");
                    else _logger.LogWarning($"{DRAId}, {correlationId}, Email not sent");
                }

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
    }
}
