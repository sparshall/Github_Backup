using EA.PMWeb.Core;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EA.PMWeb.Sample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommitmentController : ControllerBase
    {
        public readonly IPMWebProvider _provider;

        public CommitmentController(IPMWebProvider provider)
        {
            _provider = provider;
        }

        // GET: api/Commitment
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _provider.GetCommitmentsByLastUpdateDateAsync(DateTime.Parse("07-4-2019"));

            return Ok(result);
        }

    }
}
