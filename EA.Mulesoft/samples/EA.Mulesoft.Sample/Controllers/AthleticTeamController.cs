using EA.Mulesoft.Models;
using EA.Mulesoft.Providers;
using EA.Mulesoft.SampleProject.Data;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace EA.Mulesoft.Sample.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class AthleticTeamController : ControllerBase
    {
        private readonly IntDbContext _sampleContext;
        private readonly IAthleticTeamProvider _teamProvider;

        public AthleticTeamController(IAthleticTeamProvider academicProvider, IntDbContext dbContext)
        {
            _teamProvider = academicProvider;
            _teamProvider.SetCorrelationId(Guid.NewGuid().ToString());
            _sampleContext = dbContext;
        }

        [HttpPost("AthleticTeams")]
        public async Task<IActionResult> GetAthleticTeams()
        {
            var startTime = DateTime.Now;
            var resultsBuilder = new StringBuilder($"Beginning GetAthleticTeams() at {startTime:yyyy - MM - dd H: mm: ss}.\n");

            var result = await _teamProvider.GetAthleticTeamsAsync(_sampleContext);

            resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(startTime).TotalMinutes, 1)} minutes, ({Math.Round(endTime.Subtract(startTime).TotalSeconds, 2)} seconds).");

            return Ok(resultsBuilder.ToString());
        }

        [HttpPost("AthleticTeams/options")]
        public async Task<IActionResult> GetAthleticTeams([FromBody] AthleticTeamsRequestOptions options)
        {
            var startTime = DateTime.Now;
            var resultsBuilder = new StringBuilder($"Beginning GetAthleticTeams() at {startTime:yyyy - MM - dd H: mm: ss}.\n");

            var result = await _teamProvider.GetAthleticTeamsAsync(options, _sampleContext);

            resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(startTime).TotalMinutes, 1)} minutes, ({Math.Round(endTime.Subtract(startTime).TotalSeconds, 2)} seconds).");

            return Ok(resultsBuilder.ToString());
        }

        [HttpPost("AthleticTeamMemberships")]
        public async Task<IActionResult> GetAthleticTeamMemberships()
        {
            var startTime = DateTime.Now;
            var resultsBuilder = new StringBuilder($"Beginning GetAthleticTeams() at {startTime:yyyy - MM - dd H: mm: ss}.\n");

            var result = await _teamProvider.GetAthleticTeamMembershipsAsync(_sampleContext);

            resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(startTime).TotalMinutes, 1)} minutes, ({Math.Round(endTime.Subtract(startTime).TotalSeconds, 2)} seconds).");

            return Ok(resultsBuilder.ToString());
        }

        [HttpPost("AthleticTeamMemberships/options")]
        public async Task<IActionResult> GetAthleticTeamMemberships([FromBody] AthleticTeamMembershipRequestOptions options)
        {
            var startTime = DateTime.Now;
            var resultsBuilder = new StringBuilder($"Beginning GetAthleticTeams() at {startTime:yyyy - MM - dd H: mm: ss}.\n");

            var result = await _teamProvider.GetAthleticTeamMembershipsAsync(options, _sampleContext);

            resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(startTime).TotalMinutes, 1)} minutes, ({Math.Round(endTime.Subtract(startTime).TotalSeconds, 2)} seconds).");

            return Ok(resultsBuilder.ToString());
        }

    }
}
