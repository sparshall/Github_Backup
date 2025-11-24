using System;
using System.Text;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Providers;
using EA.Mulesoft.SampleProject.Data;
using Microsoft.AspNetCore.Mvc;

namespace EA.Mulesoft.SampleProject.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class OrganizationController : ControllerBase
    {
        private readonly IntDbContext _sampleContext;
        private readonly IOrganizationProvider _organizationProvider;

        public OrganizationController(IOrganizationProvider organizationProvider, IntDbContext dbContext)
        {
            _sampleContext = dbContext;
            _organizationProvider = organizationProvider;
            _organizationProvider.SetCorrelationId(Guid.NewGuid().ToString());
        }

        [HttpGet("costcenters/{id}")]
        public async Task<IActionResult> GetCostCenter([FromRoute] string id, [FromQuery] bool includeHierarchyData = false)
        {
            var startTime = DateTime.Now;
            var resultsBuilder = new StringBuilder($"Beginning GetCostCenter() at {startTime:yyyy-MM-dd H:mm:ss}.\n");

            var result = await _organizationProvider.GetCostCenterByIdAsync(id, includeHierarchyData);

            resultsBuilder.AppendLine($"Cost center {result.OrganizationId} fetched successfully.");

            var endTime = DateTime.Now;
            resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(startTime).TotalMinutes, 1)} minutes, ({Math.Round(endTime.Subtract(startTime).TotalSeconds, 2)} seconds).");

            return Ok(resultsBuilder.ToString());
        }

        [HttpPost("costcenters")]
        public async Task<IActionResult> GetCostCenters([FromBody] CostCentersRequestOptions options)
        {
            var startTime = DateTime.Now;
            var resultsBuilder = new StringBuilder($"Beginning GetCostCenters() at { startTime:yyyy - MM - dd H: mm: ss}.\n");

            var result = await _organizationProvider.GetCostCentersAsync(options, _sampleContext);

            resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(startTime).TotalMinutes, 1)} minutes, ({Math.Round(endTime.Subtract(startTime).TotalSeconds, 2)} seconds).");

            return Ok(resultsBuilder.ToString());
        }

        [HttpGet("hierarchies")]
        public async Task<IActionResult> GetHierarchies([FromQuery] string costCenterId = null, [FromQuery] string hierarchyId = null)
        {
            var startTime = DateTime.Now;
            var resultsBuilder = new StringBuilder($"Beginning Get() at {startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var options = new CostCenterHierarchyRequestOptions();
            if (!string.IsNullOrWhiteSpace(costCenterId))
            {
                options.CostCenterId = costCenterId;
            }
            if (!string.IsNullOrWhiteSpace(hierarchyId))
            {
                options.HierarchyId = hierarchyId;
            }

            var result = await _organizationProvider.GetCostCenterHierarchyAsync(options, _sampleContext);

            resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(startTime).TotalMinutes, 1)} minutes, ({Math.Round(endTime.Subtract(startTime).TotalSeconds, 2)} seconds).");

            return Ok(resultsBuilder.ToString());
        }

        [HttpGet("organization/{organizationId}")]
        public async Task<IActionResult> GetOrganization([FromRoute] string organizationId, [FromQuery] bool includeHierarchy = false)
        {
            var startTime = DateTime.Now;
            var resultsBuilder = new StringBuilder($"Beginning GetOrganizations() at { startTime:yyyy - MM - dd H: mm: ss}.\n");

            var result = await _organizationProvider.GetOrganizationByIdAsync(organizationId, includeHierarchy);

            resultsBuilder.AppendLine($"Organization ID: {result.OrganizationId}, Organization Code: {result.OrganizationCode}.");

            var endTime = DateTime.Now;
            resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(startTime).TotalMinutes, 1)} minutes, ({Math.Round(endTime.Subtract(startTime).TotalSeconds, 2)} seconds).");

            return Ok(resultsBuilder.ToString());
        }

        [HttpPost("organizations")]
        public async Task<IActionResult> GetOrganizations([FromBody] OrganizationRequestOptions options)
        {
            var startTime = DateTime.Now;
            var resultsBuilder = new StringBuilder($"Beginning GetOrganizations() at { startTime:yyyy - MM - dd H: mm: ss}.\n");

            var result = await _organizationProvider.GetOrganizationsAsync(options, _sampleContext);

            resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(startTime).TotalMinutes, 1)} minutes, ({Math.Round(endTime.Subtract(startTime).TotalSeconds, 2)} seconds).");

            return Ok(resultsBuilder.ToString());
        }

        [HttpGet("worktags/{worktagId}")]
        public async Task<IActionResult> GetWorktag([FromRoute] string worktagId)
        {
            var startTime = DateTime.Now;
            var resultsBuilder = new StringBuilder($"Beginning GetWorktag() at {startTime:yyyy-MM-dd H:mm:ss}.\n");

            var result = await _organizationProvider.GetCostCenterWorktagAsync(worktagId);

            resultsBuilder.AppendLine($"Cost center {result.CostCenterId} fetched successfully.");

            var endTime = DateTime.Now;
            resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(startTime).TotalMinutes, 1)} minutes, ({Math.Round(endTime.Subtract(startTime).TotalSeconds, 2)} seconds).");

            return Ok(resultsBuilder.ToString());
        }

        [HttpPost("worktags")]
        public async Task<IActionResult> GetWorktags([FromBody] CostCenterWorktagsRequestOptions options)
        {
            var startTime = DateTime.Now;
            var resultsBuilder = new StringBuilder($"Beginning GetWorktags() at {startTime:yyyy-MM-dd H:mm:ss}.\n");

            var result = await _organizationProvider.GetCostCenterWorktagsAsync(options, _sampleContext);

            resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(startTime).TotalMinutes, 1)} minutes, ({Math.Round(endTime.Subtract(startTime).TotalSeconds, 2)} seconds).");

            return Ok(resultsBuilder.ToString());
        }
    }
}
