using EA.PMWeb.Core;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace EA.PMWeb.Sample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MiscInvoiceController : ControllerBase
    {
        public readonly IPMWebProvider _provider;

        public MiscInvoiceController(IPMWebProvider provider)
        {
            _provider = provider;
        }
        
        public async Task<IActionResult> Get(string dateToStart="2019-07-01")
        {
            var result = await _provider.GetMiscellaneousInvoicesByLastUpdateDateAndStatusAsync(DateTime.Parse(dateToStart), "Approved");
            //var result = await _provider.GetMiscellaneousInvoicesByLastUpdateDateAsync(DateTime.Parse(dateToStart));
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetMiscById(int miscId = 101)
        {
            var result = await _provider.GetMiscellaneousByIdAsync(miscId);
            return Ok(result);
        }
    }
}