using CorrelationId.Abstractions;
using cardprodqueuetosisbmtable.Options;
using EA.TaskRunner;
using EA.TaskRunner.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using cardprodqueuetosisbmtable.Services;
using cardprodqueuetosisbmtable.Models;

namespace cardprodqueuetosisbmtable.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/DRA1")]
    [Produces("application/json")]
    [EnableCors("CORSPolicy")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ApiController]
    public class DRAController : Controller
    {
        private readonly ITask<DRA1> _dratask;
        private readonly ILogger<DRAController> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly ICorrelationContextAccessor _correlationContext;
        private readonly IManageQueue _manageQueue;

        public DRAController(ITask<DRA1> dra,
                             ILogger<DRAController> logger,
                             IOptions<DRATaskOptions> draTaskOptions,
                             ICorrelationContextAccessor correlationContext,
                             IManageQueue manageQueue)
        {
            _dratask = dra;
            _logger = logger;
            _draTaskOptions = draTaskOptions.Value;
            _correlationContext = correlationContext;
            _manageQueue = manageQueue;

        }

        [AllowAnonymous]
        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpGet("help", Name = "Help")]
        public EATaskStatus Help()
        {
            _logger.LogInformation($"{_draTaskOptions.TaskID}, Help Endpoint Called");
            return _dratask.TaskStatus;
        }

        [HttpGet("status", Name = "Status")]
        [Authorize(Roles = "read_only")]
        public EATaskStatus Status()
        {
            Console.WriteLine("Status check in progress.");
            return _dratask.TaskStatus;
        }

        [HttpPost("runtask", Name = "RunTask")]
        [Authorize(Roles = "full_access")]
        public ActionResult<EATaskStatus> RunTask()
        {
            Console.WriteLine("runtask in progress.");
            _logger.LogInformation($"{_draTaskOptions.TaskID}, RunTask Endpoint Called");

            if (_dratask.TaskStatus.IsRunningRightNow)
            {
                _logger.LogInformation($"{_draTaskOptions.TaskID}, Status Endpoint Called");
                return _dratask.TaskStatus;
            }

            try
            {

                var temp = _correlationContext.CorrelationContext.CorrelationId;

                _dratask.Start(_correlationContext.CorrelationContext.CorrelationId, $"{nameof(DRA1)} Task: {GetType().Assembly.FullName}");
                System.Threading.Thread.Sleep(_draTaskOptions.RunTaskStatusDelay);
                return _dratask.TaskStatus;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Task failed to start.");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }


        [HttpPost("queueandruntask", Name = "QueueAndRunTask")]
        public ActionResult<EATaskStatus> RunProcessData([FromBody] QueueObject queueObject)
        {

            var CorrelationID = _correlationContext.CorrelationContext.CorrelationId;

            Console.WriteLine($"{_draTaskOptions.TaskID}, {CorrelationID} QueueAndRunTask Called.");
            Console.WriteLine($"{_draTaskOptions.TaskID}, {CorrelationID} {queueObject}");

            _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID} QueueAndRunTask Called");
            try
            {
                if (_dratask.TaskStatus.IsRunningRightNow)
                {
                    _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID} QueueAndRunTask: Add Message, Return Status");
                    _manageQueue.AddObject(CorrelationID, queueObject);

                    _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID} Status Endpoint Called");
                    System.Threading.Thread.Sleep(_draTaskOptions.RunTaskStatusDelay);
                    return _dratask.TaskStatus;
                }

           

                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID} QueueAndRunTask: Add Message, Run Task, Return Status");
                _manageQueue.AddObject(CorrelationID, queueObject);

                _dratask.Start(_correlationContext.CorrelationContext.CorrelationId, $"{nameof(DRA1)} Task: {GetType().Assembly.FullName}");
                System.Threading.Thread.Sleep(_draTaskOptions.RunTaskStatusDelay);
                return _dratask.TaskStatus;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Task failed to start.");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }


    }

}