using System.Collections.Generic;
using System.Threading.Tasks;
using EA.PMWeb.Core;
using EA.PMWeb.Core.ViewModels.Location.svc;
using Microsoft.AspNetCore.Mvc;


namespace EA.PMWeb.Sample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuildingController : ControllerBase
    {
        public readonly IPMWebProvider _provider;

        public BuildingController(IPMWebProvider provider)
        {
            _provider = provider;
        }

        // GET: api/Building
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/Building/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var result = await _provider.GetBuildingById(id);
            return new JsonResult(result);
        }

        // POST: api/Building/Add
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] BuildingInfoViewModel buildingViewModel)
        {
            var result = await _provider.AddBuildingEntriesAsync(buildingViewModel);
            return Ok(result);
        }

        // POST: api/Building/Update
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] BuildingInfoViewModel buildingViewModel)
        {

            var resultInfoViewModel = await _provider.UpdateBuildingEntriesAsync(buildingViewModel);
            return new JsonResult(resultInfoViewModel);
        }

        [HttpGet("CheckStatus")]
        public async Task<IActionResult> CheckStatus()
        {
            var result = await _provider.CheckBuildingServiceAlive();
            return new JsonResult(result);
        }
    }
}
