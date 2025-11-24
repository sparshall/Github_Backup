using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.SampleProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.SampleProject.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class WorkerController : ControllerBase
    {
        private readonly IntDbContext _sampleContext;
        private readonly IWorkerProvider _workerProvider;
        private readonly WorkerRequestOptions _workerRequestOptions;

        private DateTime _startTime;
        private StringBuilder _resultsBuilder;

        public WorkerController(IWorkerProvider WorkerProvider, IntDbContext sampleContext)
        {
            _sampleContext = sampleContext;
            _workerProvider = WorkerProvider;
            _workerProvider.SetCorrelationId(Guid.NewGuid().ToString());
            _workerRequestOptions = new WorkerRequestOptions
            {
                DeltaFrom = DateTime.Now.AddDays(-10),
                DeltaTo = DateTime.Now,
                Page = 1,
                Count = 100,
                Sections = new List<SectionType>
                {
                    SectionType.Personal,
                    SectionType.Employment,
                    SectionType.Organizations,
                    SectionType.BenefitEligibility,
                    SectionType.BenefitEnrollments,
                    SectionType.Roles,
                    SectionType.Staffing,
                    SectionType.Education,
                    SectionType.Photo,
                    SectionType.Qualifications,
                    SectionType.Compensation
                },
                ExcludeContingentWorkers = true,
                EntryDate = DateTime.UtcNow,
                UseBulkEndPoint = false
            };

        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            // We will test EA-8410
            var options = new WorkerRequestOptions
            {
                Status = Models.Domain.Workers.WorkerStatus.All,
                Count = 500, //100 is the default
                Page = 1,
                Sections = new List<SectionType>
                {
                    //SectionType.Personal,
                    //SectionType.Employment,
                    //SectionType.Organizations,
                    //SectionType.BenefitEligibility,
                    //SectionType.BenefitEnrollments,
                    //SectionType.Roles,
                    //SectionType.Staffing,
                    //SectionType.Education,
                    //SectionType.Photo,
                    //SectionType.Qualifications
                    //,
                    //SectionType.Compensation
                },
                //ExcludeContingentWorkers = true,
                //EntryDate = DateTime.Now, //DateTime.Now.Date.AddDays(-600),
                //UseBulkEndPoint = true,
                DeltaFrom = DateTime.Now.Date.AddDays(-30),
                //DeltaFrom = DateTimeOffset.Parse("2022-11-28T05:00:00Z"),
                DeltaTo = DateTime.Now,
                MaxRecord = 0
            };
            ////Original test
            //var workers = await _workerProvider.GetWorkersAsync(_workerRequestOptions,_sampleContext);
            //var future = await _workerProvider.GetFutureWorkersAsync(_workerRequestOptions, _sampleContext);
            //var primaryList = new string[]
            //{
            //    //"1353430052",
            //    "1353430118",
            //    "1353430872",
            //    "1353431367",
            //    "1353443368",
            //    "1353443423",
            //    "1353444415",
            //    "1353447017",
            //    "1353458696",
            //    "1353468960",
            //    "1353474162",
            //    "1353479141",
            //    "1353479164",
            //    "1353479304",
            //    "1353479781",
            //    "1353481245",
            //    "1353481272",
            //    "1353481562",
            //    "1353624085",
            //    "1353632387"
            //};

            //var workers = await _workerProvider.GetWorkersAsync(_workerRequestOptions,_sampleContext);


            var actualWorkers = await _workerProvider.GetWorkersAsync(options, _sampleContext,null,true);
            var futureWorkers = await _workerProvider.GetFutureWorkersAsync(options, _sampleContext,null,false);

            var count = _sampleContext.Workers.Count();

            //return Ok(actualWorkers);
            return Ok(count);
        }

        [HttpPost("ids")]
        public async Task<IActionResult> GetAllIds([FromBody] WorkerIdsRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning GetAllIds(options) at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _workerProvider.GetWorkerIdsAsync(options);

            _resultsBuilder.AppendLine($"Total records processed: {result?.Count() ?? 0}");

            var firstId = result?.FirstOrDefault();
            if (firstId != null)
            {
                _resultsBuilder.AppendLine($"First result universal ID: {firstId.UniversalId}, worker ID: {firstId.WorkerId}, worker type: {firstId.WorkerType}.");
            }

            var workerOptions = new WorkerRequestOptions
            {
                IDs = result?.Select(w => w.WorkerId)?.ToList(),
                IDType = WorkerIdType.WorkerId,
                Sections = new List<SectionType> { SectionType.Personal, SectionType.Compensation, SectionType.Employment, SectionType.Organizations, SectionType.Roles, SectionType.Qualifications },
                UseBulkEndPoint = true
            };

            _resultsBuilder.AppendLine($"Beginning GetWorkersAsync(workerOptions[IDs]) at {DateTime.Now:yyyy-MM-dd HH:mm:ss}.");

            var workersResult = await _workerProvider.GetWorkersAsync(workerOptions, _sampleContext, GetWorkersCallback);
            _resultsBuilder.AppendLine($"Retrieved {workersResult} workers using the IDs list of {result.Count()} item(s).");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] WorkerRequestOptions options, [FromQuery] string findWorkerId = null)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning Post(options) at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _workerProvider.GetWorkersAsync(options ?? _workerRequestOptions, _sampleContext, GetWorkersCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var worker = _sampleContext.Workers?
                .Include(w => w.Contact)
                .Include(w => w.EmploymentProfile)
                .ThenInclude(e => e.EmploymentPosition)
                .Include(t => t.Education)
                .FirstOrDefault(w => string.Equals(w.WorkerId, findWorkerId, StringComparison.OrdinalIgnoreCase));
            if (worker != null)
            {
                _resultsBuilder.AppendLine();
                _resultsBuilder.AppendLine($"Worker {worker.WorkerId} is student? {worker.EmploymentProfile.IsStudent}");
                _resultsBuilder.AppendLine();
            }

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        private void GetWorkersCallback()
        {
            var callbackTime = DateTime.Now;

            _resultsBuilder.AppendLine($"Callback invoked. Execution time: {Math.Round(callbackTime.Subtract(_startTime).TotalMinutes, 1)} minutes, {Math.Round(callbackTime.Subtract(_startTime).TotalSeconds, 2)} seconds.");
            _resultsBuilder.AppendLine($"\tCurrent Memory: {GC.GetTotalMemory(false) / 1024}KB. GCs Gen0:{GC.CollectionCount(0)} Gen1:{GC.CollectionCount(1)} Gen2:{GC.CollectionCount(2)}");
        }
    }
}
