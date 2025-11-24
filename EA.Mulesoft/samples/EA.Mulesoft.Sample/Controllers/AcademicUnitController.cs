using System;
using System.Text;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Providers;
using EA.Mulesoft.SampleProject.Data;
using Microsoft.AspNetCore.Mvc;

namespace EA.Mulesoft.SampleProject.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class AcademicUnitController : ControllerBase
    {
        private readonly IntDbContext _sampleContext;
        private readonly IAcademicUnitProvider _academicUnitProvider;
        private readonly AcademicUnitRequestOptions _academicUnitRequestOptions;

        private DateTime _startTime;
        private StringBuilder _resultsBuilder;

        public AcademicUnitController(IAcademicUnitProvider academicUnitProvider, IntDbContext dbContext)
        {
            _academicUnitProvider = academicUnitProvider;
            _academicUnitProvider.SetCorrelationId(Guid.NewGuid().ToString());
            _sampleContext = dbContext;
            _academicUnitRequestOptions = new AcademicUnitRequestOptions
            {
                Count = 100,
                EffectiveDate = DateTime.Now.AddDays(-30)
            };
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AcademicUnitRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning Post() at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _academicUnitProvider.GetAcademicUnitsAsync(options ?? _academicUnitRequestOptions, _sampleContext, GetAcademicUnitsCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        private void GetAcademicUnitsCallback()
        {
            var callbackTime = DateTime.Now;

            _resultsBuilder.AppendLine($"Callback invoked. Execution time: {Math.Round(callbackTime.Subtract(_startTime).TotalMinutes, 1)} minutes, {Math.Round(callbackTime.Subtract(_startTime).TotalSeconds, 2)} seconds.");
            _resultsBuilder.AppendLine($"\tCurrent Memory: {GC.GetTotalMemory(false) / 1024}KB. GCs Gen0:{GC.CollectionCount(0)} Gen1:{GC.CollectionCount(1)} Gen2:{GC.CollectionCount(2)}");
        }
    }
}