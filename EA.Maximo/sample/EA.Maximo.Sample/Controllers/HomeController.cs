using System.Threading.Tasks;
using EA.Maximo.Services;
using Microsoft.AspNetCore.Mvc;

namespace EA.Maximo.Sample.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly ISystemInfoService _systemInfoService;

        public HomeController(ISystemInfoService systemInfoService)
        {
            _systemInfoService = systemInfoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var systemInfoResult = await _systemInfoService.GetSystemInfoAsync();

            var whoamiResult = await _systemInfoService.GetWhoAmIAsync();

            return Ok($"System URL: {systemInfoResult.RdfAbout}, Identity: {whoamiResult.LoginUserName}");
        }
    }
}
