using System.Collections.Generic;
using System.Threading.Tasks;
using EA.PMWeb.Core;
using EA.PMWeb.Core.ViewModels.Location.svc;
using Microsoft.AspNetCore.Mvc;


namespace EA.PMWeb.Sample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FloorController : ControllerBase
    {
        public readonly IPMWebProvider _provider;

        public FloorController(IPMWebProvider provider)
        {
            _provider = provider;
        }

        // GET: api/FloorID
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/FloorID/5
        // [HttpGet("{id}")]
        [HttpGet]
        public async Task<IActionResult> Get(string id)
        {
            var result = await _provider.GetFloorById(id);
            return new JsonResult(result);
        }

        // POST: api/FloorID/Add
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] FloorInfoViewModel floorViewModel)
        {
            var result = await _provider.AddFloorEntriesAsync(floorViewModel);
            return Ok(result);
        }

        // POST: api/FloorID/Update
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] FloorInfoViewModel floorViewModel)
        {

            var resultInfoViewModel = await _provider.UpdateFloorEntriesAsync(floorViewModel);
            return new JsonResult(resultInfoViewModel);
        }

        [HttpGet("CheckStatus")]
        public async Task<IActionResult> CheckStatus()
        {
            var result = await _provider.CheckFloorServiceAlive();
            return new JsonResult(result);
        }
    }
}
