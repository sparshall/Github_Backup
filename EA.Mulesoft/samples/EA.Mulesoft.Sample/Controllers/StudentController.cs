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
    public class StudentController : ControllerBase
    {
        private readonly IntDbContext _sampleContext;
        private readonly IStudentProvider _studentProvider;

        private DateTime _startTime;
        private StringBuilder _resultsBuilder;

        public StudentController(IStudentProvider studentProvider, IntDbContext dbContext)
        {
            _sampleContext = dbContext;
            _studentProvider = studentProvider;
            _studentProvider.SetCorrelationId(Guid.NewGuid().ToString());
        }

        [HttpPost]
        public async Task<IActionResult> PostToDatabase([FromBody] StudentRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning PostToDatabase at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _studentProvider.GetStudentsAsync(options, _sampleContext, GetStudentsCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        private void GetStudentsCallback()
        {
            var callbackTime = DateTime.Now;

            _resultsBuilder.AppendLine($"Callback invoked. Execution time: {Math.Round(callbackTime.Subtract(_startTime).TotalMinutes, 1)} minutes, {Math.Round(callbackTime.Subtract(_startTime).TotalSeconds, 2)} seconds.");
            _resultsBuilder.AppendLine($"\tCurrent Memory: {GC.GetTotalMemory(false) / 1024}KB. GCs Gen0:{GC.CollectionCount(0)} Gen1:{GC.CollectionCount(1)} Gen2:{GC.CollectionCount(2)}");
        }
    }
}
