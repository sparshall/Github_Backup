using System;
using System.Text;
using System.Threading.Tasks;
using EA.Mulesoft.SampleProject.Data;
using Microsoft.AspNetCore.Mvc;

namespace EA.Mulesoft.SampleProject.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class AcademicAffiliateController : ControllerBase
    {
        private readonly IntDbContext _sampleContext;
        private readonly IAcademicAffiliateProvider _academicAffiliateProvider;

        private DateTime _startTime;
        private StringBuilder _resultsBuilder;

        public AcademicAffiliateController(IAcademicAffiliateProvider AcademicAffiliateProvider, IntDbContext sampleContext)
        {
            _sampleContext = sampleContext;
            _academicAffiliateProvider = AcademicAffiliateProvider;
            _academicAffiliateProvider.SetCorrelationId(Guid.NewGuid().ToString());
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning Get() at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _academicAffiliateProvider.GetAcademicAffiliatesAsync(_sampleContext, GetAcademicAffiliatesCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes, {Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds.");

            return Ok(_resultsBuilder.ToString());
        }

        private void GetAcademicAffiliatesCallback()
        {
            var callbackTime = DateTime.Now;

            _resultsBuilder.AppendLine($"Callback invoked. Execution time: {Math.Round(callbackTime.Subtract(_startTime).TotalMinutes, 1)} minutes, {Math.Round(callbackTime.Subtract(_startTime).TotalSeconds, 2)} seconds.");
            _resultsBuilder.AppendLine($"\tCurrent Memory: {GC.GetTotalMemory(false) / 1024}KB. GCs Gen0:{GC.CollectionCount(0)} Gen1:{GC.CollectionCount(1)} Gen2:{GC.CollectionCount(2)}");
        }
    }
}
