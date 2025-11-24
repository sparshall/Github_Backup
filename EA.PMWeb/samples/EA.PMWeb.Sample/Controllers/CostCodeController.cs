using System.Threading.Tasks;
using EA.PMWeb.Core;
using Microsoft.AspNetCore.Mvc;

namespace EA.PMWeb.Sample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CostCodeController : ControllerBase
    {

        public readonly IPMWebProvider _provider;

        public CostCodeController(IPMWebProvider provider)
        {
            _provider = provider;
        }
        // GET: api/CodeCode
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return await Task.FromResult(Ok("Please provide project number and cost code as parameters, for example https://localhost:44344/api/costcode/projectnumber/costcode"));
        }

        // GET: api/CostCode/5/1
        //2 Working Examples below
        //api/CostCode/2017592X/01-300-300 00 00
        //api/CostCode/170004/01-000-000 00 00

        [HttpGet("{projectNumber}/{costCode}", Name = "GetCostCode")]
        public async Task<IActionResult> Get([FromRoute] string projectNumber, string costCode)
        {
            var result = await _provider.GetCostCodeDetailFullInfoAsync(projectNumber, costCode);
            return Ok(result);
        }

        [HttpGet("{projectNumber}", Name = "GetCostCodeByProjectNumber")]
        public async Task<IActionResult> Get([FromRoute] string projectNumber)
        {
            var result = await _provider.GetCostCodeByProjectNumberAsync(projectNumber);
            return Ok(result);
        }
    }
}
