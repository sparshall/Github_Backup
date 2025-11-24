using System;
using System.Text;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Providers;
using EA.Mulesoft.SampleProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.SampleProject.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class BadgeMasterController : ControllerBase
    {
        private readonly IntDbContext _sampleContext;
        private readonly IBadgeMasterProvider _badgeMasterProvider;

        private DateTime _startTime;
        private StringBuilder? _resultsBuilder;

        public BadgeMasterController(IBadgeMasterProvider badgeMasterProvider, IntDbContext dbContext)
        {
            _sampleContext = dbContext;
            _badgeMasterProvider = badgeMasterProvider;
            _badgeMasterProvider.SetCorrelationId(Guid.NewGuid().ToString());
        }

        [HttpPost]
        public async Task<IActionResult> PostToDatabase([FromBody] BadgeMasterRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning PostToDatabase at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _badgeMasterProvider.GetBadgeMasterAsync(options, _sampleContext, GetBadgesCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            int number = GetSomeBadges();

            return Ok(_resultsBuilder.ToString());
        }

        private int GetSomeBadges()
        {
            var badges = _sampleContext
                .BadgeMaster
                .Take(500)
                .AsNoTracking()
                .ToList();


            return badges.Count();
        }


        private void GetBadgesCallback()
        {
            var callbackTime = DateTime.Now;

            _resultsBuilder.AppendLine($"Callback invoked. Execution time: {Math.Round(callbackTime.Subtract(_startTime).TotalMinutes, 1)} minutes, {Math.Round(callbackTime.Subtract(_startTime).TotalSeconds, 2)} seconds.");
            _resultsBuilder.AppendLine($"\tCurrent Memory: {GC.GetTotalMemory(false) / 1024}KB. GCs Gen0:{GC.CollectionCount(0)} Gen1:{GC.CollectionCount(1)} Gen2:{GC.CollectionCount(2)}");
        }
    }
}

