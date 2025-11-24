using System;
using System.Text;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Providers;
using EA.Mulesoft.SampleProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.SampleProject.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class AcademicPeriodsController : ControllerBase
    {
        private readonly IntDbContext _sampleContext;
        private readonly IAcademicPeriodsProvider _periodsProvider;

        private DateTime _startTime;
        private StringBuilder _resultsBuilder;

        public AcademicPeriodsController(IAcademicPeriodsProvider periodsProvider, IntDbContext dbContext)
        {
            _sampleContext = dbContext;
            _periodsProvider = periodsProvider;
            _periodsProvider.SetCorrelationId(Guid.NewGuid().ToString());
        }

        [HttpPost]
        public async Task<IActionResult> PostToDatabase([FromBody] AcademicPeriodsRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning PostToDatabase at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            options.Count = 500;
            options.Page = 1;

            //works as expected
            //options.AcademicPeriodId = "Fall_2024";

            var result = await _periodsProvider.GetAcademicPeriodsAsync(options, _sampleContext, GetPeriodsCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            int number = GetSomePeriods();

            return Ok(_resultsBuilder.ToString());
        }

        [HttpPost("details")]
        public async Task<IActionResult> PostToDatabase([FromBody] AcademicPeriodDetailsRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning PostToDatabase at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            options.Count = 500;
            options.Page = 1;

            //works as expected
            //options.AcademicPeriodId = "Fall_2024";

            var result = await _periodsProvider.GetAcademicPeriodDetailsAsync(options, _sampleContext, GetPeriodsCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            int number = GetSomePeriodDetials();

            return Ok(_resultsBuilder.ToString());
        }

        private int GetSomePeriods()
        {
            var periods = _sampleContext
                .Periods
                .Take(500)
                .AsNoTracking()
                .ToList();


            return periods.Count();
        }

        private int GetSomePeriodDetials()
        {
            var periodDetails = _sampleContext
                .PeriodDetails
                .Take(500)
                .AsNoTracking()
                .ToList();


            return periodDetails.Count();
        }

        private void GetPeriodsCallback()
        {
            var callbackTime = DateTime.Now;

            _resultsBuilder.AppendLine($"Callback invoked. Execution time: {Math.Round(callbackTime.Subtract(_startTime).TotalMinutes, 1)} minutes, {Math.Round(callbackTime.Subtract(_startTime).TotalSeconds, 2)} seconds.");
            _resultsBuilder.AppendLine($"\tCurrent Memory: {GC.GetTotalMemory(false) / 1024}KB. GCs Gen0:{GC.CollectionCount(0)} Gen1:{GC.CollectionCount(1)} Gen2:{GC.CollectionCount(2)}");
        }
    }
}

