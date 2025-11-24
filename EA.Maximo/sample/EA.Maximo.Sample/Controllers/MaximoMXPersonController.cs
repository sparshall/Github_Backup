using System.Threading.Tasks;
using EA.Maximo.Models;
using EA.Maximo.Models.MXPerson;
using EA.Maximo.Services;
using Microsoft.AspNetCore.Mvc;

namespace EA.Maximo.Sample.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MaximoMXPersonController : ControllerBase
    {
        private readonly IMaximoMXPersonService _maximoService;

        public MaximoMXPersonController(IMaximoMXPersonService maximoService)
        {
            _maximoService = maximoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var mXPersonResult = await _maximoService.GetMXPersonsAsync("GUNDU098765");

            return Ok($"personid: {mXPersonResult?.personid}");
        }

        // POST: api/Maximo/Update
        [HttpPost("Update")]
        public async Task<IActionResult> Save([FromBody] Member person)
        {
            var result = await _maximoService.SaveMXPersonsAsync(person);
            return Ok(result);
        }
    }
}
