using System;
using System.Text;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Providers;
using EA.Mulesoft.SampleProject.Data;
using Microsoft.AspNetCore.Mvc;

namespace EA.Mulesoft.SampleProject.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly IntDbContext _dbContext;
        private readonly IPersonProvider _personProvider;

        private DateTime _startTime;
        private StringBuilder _resultsBuilder;

        public PersonController(IPersonProvider personProvider, IntDbContext dbContext)
        {
            _dbContext = dbContext;
            _personProvider = personProvider;
            _personProvider.SetCorrelationId(Guid.NewGuid().ToString());
        }

        [HttpGet("ids/{personId}")]
        public async Task<IActionResult> GetPersonId(string personId, [FromQuery] PersonIdType idType)
        {
            _startTime = DateTime.Now;
            idType = PersonIdType.WorkerId;//"Worker_id";

            _resultsBuilder = new StringBuilder($"Beginning GetPersonId({personId}) at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _personProvider.GetPersonIdAsync(personId, idType);
            _resultsBuilder.AppendLine(result?.ToString() ?? "No person ID found.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }


        [HttpGet("ids/Test429Response")]
        public async Task<IActionResult> GetPersonIdLoad()
        {
            _startTime = DateTime.Now;
            //commented lines to apply load to server for testing.  Leaving to recreate if needed later. BW
            string personId = "026344";
            PersonIdType idType = PersonIdType.WorkerId;//"Worker_id";

            _resultsBuilder = new StringBuilder($"Beginning GetPersonId({personId}) at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");
            int count = 0;
            while (count < 2000)
            {
                count++;
                var result = await _personProvider.GetPersonIdAsync(personId, idType);
                _resultsBuilder.AppendLine(result?.ToString() ?? "No person ID found.");
            }

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }


        [HttpPost("ids")]
        public async Task<IActionResult> GetPersonIds([FromBody] PersonIdRequestOptions options)
        {
            _startTime = DateTime.Now;
            options.Count = 500;
            options.Page = 1;
            options.Filters = new List<string>();
            options.Filters.Add("IsActive");
            options.Filters.Add("IsEmployee");
            options.Filters.Add("IsStudent");
            options.Filters.Add("IsAcademicAffiliate");

            _resultsBuilder = new StringBuilder($"Beginning GetPersonIds({options.Count}, {options.Page}) at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _personProvider.GetPersonIdsAsync(options, _dbContext);
            _resultsBuilder.AppendLine($"{result} person IDs found.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }
    }
}
