using EA.TaskRunner;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;
using wdcchtoarch.Options;

namespace wdcchtoarch
{
    public class DRA1 : IRunnable
    {
        private readonly ILogger<DRA1> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly IMulesoftManager _mulesoftManager;


        public DRA1(ILogger<DRA1> logger, DRATaskOptions draTaskOptions, IMulesoftManager mulesoftManager)
        {
            // If you need to use the EA.FILEIO nuget package - It will need to be added. We have the options here as a help.
            _draTaskOptions = draTaskOptions;
            _mulesoftManager = mulesoftManager;
            _logger = logger;
        }

        public Task RunAsync(ITask currentTask, CancellationToken cancellationToken)
        {
            var correlationId = currentTask.TaskStatus?.LastRunId;
            if (string.IsNullOrEmpty(correlationId))
            {
                return Task.FromException(new ArgumentNullException(nameof(correlationId), "Correlation ID is required."));
            }
            _mulesoftManager.CorrelationId = correlationId;
            var DRAId = _draTaskOptions.TaskID;

            try
            {
                _logger.LogInformation($"{DRAId}, {correlationId}, Task: Begin work");
              
                #region [===== Cost Center Hierarchy Logic ==========]
                var organization = _mulesoftManager.GetAllCostCenterHierarchyAsync().GetAwaiter().GetResult();

                if (organization < 0)
                {
                    _logger.LogError($"{DRAId}, {correlationId}, Error While getting organization.");
                    return Task.FromException(new Exception("Error While getting CostCenter, So DRA work failed"));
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
            return Task.CompletedTask;
        }
    }
}

