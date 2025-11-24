using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EA.PMWeb.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EA.PMWeb.Sample.Controllers
{


    [Route("api/[controller]")]
    [ApiController]
    public class CommitmentCOController : ControllerBase
    {

        public readonly IPMWebProvider _provider;

        public CommitmentCOController(IPMWebProvider provider)
        {
            _provider = provider;
        }
        // GET: api/CommitmentCO
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _provider.GetCommitmentCOsByLastUpdateDateAsync(DateTime.Parse("07-4-2019"));

            return Ok(result);

        }

        // GET: api/CommitmentCO/Status
        // Two known statuses are Approved and Submitted
        [HttpGet("{status}", Name = "Get")]
        public async Task<IActionResult> Get(string status)
        {
            var result = await _provider.GetCommitmentCOsByLastUpdateDateAndStatusAsync(DateTime.Parse("07-4-2019"),status);

            return Ok(result);

        }

        // POST: api/CommitmentCO
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT: api/CommitmentCO/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE: api/ApiWithActions/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
