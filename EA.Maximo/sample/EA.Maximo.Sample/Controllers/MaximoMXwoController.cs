using System.Collections.Generic;
using System.Threading.Tasks;
using EA.Maximo.Models.MXglcomp;
using EA.Maximo.Models.MXmxwo;
using EA.Maximo.Services;
using Microsoft.AspNetCore.Mvc;

namespace EA.Maximo.Sample.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MaximoMXwoController : ControllerBase
    {
        private readonly IMaximoMXwoService _maximoService;

        public MaximoMXwoController(IMaximoMXwoService maximoService)
        {
            _maximoService = maximoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var mXPersonResult = await _maximoService.GetMXwoAsync("2020-05-01", 1);

            int totalPagesInDelta = mXPersonResult?.responseInfo?.totalPages > 0 ? mXPersonResult.responseInfo.totalPages : 0;
            List<MXwo> mxdata = new List<MXwo>();
            if (totalPagesInDelta > 1)//since it has already run for first page
            {
                for (int page = 2; page <= totalPagesInDelta; page++)
                {

                    mxdata.Add(await _maximoService.GetMXwoAsync("2020-05-01", page));
                }
            }

            return Ok($"workorderid: {mXPersonResult?.member[0].workorderid}");
        }
    }
}
