using System.Threading.Tasks;
using EA.Maximo.Models.MXglcomp;
using EA.Maximo.Services;
using Microsoft.AspNetCore.Mvc;

namespace EA.Maximo.Sample.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MaximoMXglcompController : ControllerBase
    {
        private readonly IMaximoMXglcompService _maximoService;

        public MaximoMXglcompController(IMaximoMXglcompService maximoService)
        {
            _maximoService = maximoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var mXPersonResult = await _maximoService.GetMXglcompsAsync("GUNDU098765");

            return Ok($"comptext: {mXPersonResult?.comptext}");
        }

        // POST: api/Maximo/Update
        [HttpPost("Update")]
        public async Task<IActionResult> Save([FromBody] Member person)
        {
            var result = await _maximoService.SaveMXglcompsAsync(person);
            return Ok(result);
        }
    }
}
