using System.Collections.Generic;
using System.Threading.Tasks;
using EA.PMWeb.Core;
using EA.PMWeb.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EA.PMWeb.Sample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class APPaymentController : ControllerBase
    {
        public readonly IPMWebProvider _provider;

        public APPaymentController(IPMWebProvider provider)
        {
            _provider = provider;
        }

        // GET: api/APPayment
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/APPayment/111PayApp06
        // GET: api/APPayment/111PayApp06/SUPPLIER_INVOICE-6-13555
        [HttpGet("{id}/{reference?}")]
        public async Task<IActionResult> Get([FromRoute] string id, [FromRoute] string reference = null)
        {
            var result = await _provider.GetAPPaymentById(id, reference);
            return new JsonResult(result);
        }

        // POST: api/APPayment/Add
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] APPaymentViewModel aPPaymentViewModel)
        {
            var result = await _provider.AddAPPaymentAsync(aPPaymentViewModel);
            return Ok(result);
        }

        // POST: api/APPayment/Update
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] APPaymentViewModel aPPaymentViewModel)
        {

            var resultInfoViewModel = await _provider.UpdateAPPaymentAsync(aPPaymentViewModel);
            return new JsonResult(resultInfoViewModel);
        }

        // GET: api/APPayment/CheckStatus
        [HttpGet("CheckStatus")]
        public async Task<IActionResult> CheckStatus()
        {
            var result = await _provider.CheckAPPaymentServiceAlive();
            return new JsonResult(result);
        }
    }
}
