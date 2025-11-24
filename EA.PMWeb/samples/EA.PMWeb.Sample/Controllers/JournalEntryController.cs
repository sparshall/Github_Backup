using System.Collections.Generic;
using System.Threading.Tasks;
using EA.PMWeb.Core;
using EA.PMWeb.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;


namespace EA.PMWeb.Sample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JournalEntryController : ControllerBase
    {
        public readonly IPMWebProvider _provider;

        public JournalEntryController(IPMWebProvider provider)
        {
            _provider = provider;
        }

        // GET: api/JournalEntry
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/JournalEntry/5
        [HttpGet("{id}")]
        //[HttpGet]
        public async Task<IActionResult> Get(string id)
        {
            var result = await _provider.GetJournalEntryById(id);
            return new JsonResult(result);
        }

        //// POST: api/JournalEntry/Add
        //[HttpPost("Add")]
        //public async Task<IActionResult> Add([FromBody] JournalEntryViewModel journalViewModel)
        //{
        //    var result = await _provider.AddJournalEntriesAsync(journalViewModel);
        //    return Ok(result);
        //}

        //// POST: api/JournalEntry/Update
        //[HttpPost("Update")]
        //public async Task<IActionResult> Update([FromBody] JournalEntryViewModel journalViewModel)
        //{

        //    var resultInfoViewModel = await _provider.UpdateJournalEntriesAsync(journalViewModel);
        //    return new JsonResult(resultInfoViewModel);
        //}

        //[HttpGet("CheckStatus")]
        //public async Task<IActionResult> CheckStatus()
        //{
        //    var result = await _provider.CheckJournalEntriesServiceAlive();
        //    return new JsonResult(result);
        //}
    }
}
