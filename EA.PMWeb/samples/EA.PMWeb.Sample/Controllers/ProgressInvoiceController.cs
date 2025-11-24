using EA.PMWeb.Core;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace EA.PMWeb.Sample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProgressInvoiceController : ControllerBase
    {
        public readonly IPMWebProvider _provider;

        public ProgressInvoiceController(IPMWebProvider provider)
        {
            _provider = provider;
        }
        public async Task<IActionResult> Get(string dateToStart="2019-07-01")
        {
            var result = await _provider.GetProgressInvoicesByLastUpdateDateAndStatusAsync(DateTime.Parse(dateToStart), "Approved");
            //var result = await _provider.GetMiscellanousInvoicesByLastUpdateDateAsync(DateTime.Parse(dateToStart));
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetProgressById(int progressInvoiceId = 10)
        {
            var result = await _provider.GetProgressInvoiceByIdAsync(progressInvoiceId);
            return Ok(result);
        }
    }
}