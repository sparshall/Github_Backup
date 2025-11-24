using System.Collections.Generic;
using System.Threading.Tasks;
using EA.PMWeb.Core;
using EA.PMWeb.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EA.PMWeb.Sample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        public readonly IPMWebProvider _provider;

        public CompanyController(IPMWebProvider provider)
        {
            _provider = provider;
        }

        // GET: api/Company
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/Company/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var result = await _provider.GetCompanyById(id);

            return new JsonResult(result);
        }

        // GET: api/Company
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CompanyViewModel value)
        {

            var resultInfoViewModel = await _provider.UpdateCompany(value);
            return new JsonResult(resultInfoViewModel);
        }

        // GET: api/Company/add
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] CompanyViewModel companyViewModel)
        {
            var result = await _provider.AddCompanyAsync(companyViewModel);
            return Ok(result);
        }
        
        // DELETE: api/Company/Delete/5
        [HttpPost("Delete/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _provider.DeleteCompanyAsync(id);
            return new JsonResult(result);
        }
    }
}
