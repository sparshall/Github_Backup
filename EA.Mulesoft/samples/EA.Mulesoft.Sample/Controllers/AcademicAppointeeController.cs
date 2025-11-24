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
    public class AcademicAppointeeController : ControllerBase
    {
        private readonly IntDbContext _sampleContext;
        private readonly IAcademicAppointeeProvider _academicAppointeeProvider;

        private DateTime _startTime;
        private StringBuilder _resultsBuilder;

        public AcademicAppointeeController(IntDbContext sampleContext,
            IAcademicAppointeeProvider academicAppointeeProvider)
        {
            _sampleContext = sampleContext;
            _academicAppointeeProvider = academicAppointeeProvider;
            _academicAppointeeProvider.SetCorrelationId(Guid.NewGuid().ToString());
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AcademicAppointeeRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning Post(options) at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _academicAppointeeProvider.GetAcademicAppointeesAsync(options, _sampleContext);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }
    }
}
