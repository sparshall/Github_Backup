using System;
using System.Text;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Providers;
using EA.Mulesoft.SampleProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.SampleProject.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class AcademicProgramController : ControllerBase
    {
        private readonly IntDbContext _sampleContext;
        private readonly IAcademicProgramProvider _academicProgramProvider;

        private DateTime _startTime;
        private StringBuilder _resultsBuilder;

        public AcademicProgramController(IAcademicProgramProvider AcademicProgramProvider, IntDbContext sampleContext)
        {
            _sampleContext = sampleContext;
            _academicProgramProvider = AcademicProgramProvider;
            _academicProgramProvider.SetCorrelationId(Guid.NewGuid().ToString());
        }

        [HttpPost("")]
        public async Task<IActionResult> GetAcademicPrograms()
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning Get() at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _academicProgramProvider.GetAcademicProgramsAsync(_sampleContext, GetAcademicProgramCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes, {Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds.");

            var num = GetSomePrograms();

            return Ok(_resultsBuilder.ToString());
        }

        [HttpPost("options")]
        public async Task<IActionResult> GetAcademicPrograms([FromBody] AcademicProgramRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning Get() at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _academicProgramProvider.GetAcademicProgramsAsync(options, _sampleContext, GetAcademicProgramCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes, {Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds.");

            var num = GetSomePrograms();

            return Ok(_resultsBuilder.ToString());
        }

        [HttpPost("Details")]
        public async Task<IActionResult> GetAcademicProgramDetails([FromBody] AcademicProgramDetailRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning Get() at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var result = await _academicProgramProvider.GetAcademicProgramDetailsAsync(options, _sampleContext, GetAcademicProgramCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes, {Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds.");

            var num = GetSomeProgramDetails();

            return Ok(_resultsBuilder.ToString());
        }


        private void GetAcademicProgramCallback()
        {
            var callbackTime = DateTime.Now;

            _resultsBuilder.AppendLine($"Callback invoked. Execution time: {Math.Round(callbackTime.Subtract(_startTime).TotalMinutes, 1)} minutes, {Math.Round(callbackTime.Subtract(_startTime).TotalSeconds, 2)} seconds.");
            _resultsBuilder.AppendLine($"\tCurrent Memory: {GC.GetTotalMemory(false) / 1024}KB. GCs Gen0:{GC.CollectionCount(0)} Gen1:{GC.CollectionCount(1)} Gen2:{GC.CollectionCount(2)}");
        }

        private int GetSomePrograms()
        {
            var programs =
                _sampleContext.AcademicPrograms
                .Take(500)
                .Include(p => p.EducationalTaxonomyCodes)
                .Include(p =>p.AllowedLocations)
                .Include(p => p.AllowedApplicantTypes)
                .Include(p => p.ProgramAreas)
                .Include(p => p.DefaultCredentials)
                .Include(p => p.OtherAvailableCredentials)
                .Include(p => p.AddableConfigurations)
                .ThenInclude(p => p.AdditionalAcademicLevels)
                .Include(p => p.AddableConfigurations)
                .ThenInclude(p => p.AdditionalProgramOfStudyTypes)
                .Include(p => p.AddableConfigurations)
                .ThenInclude(p => p.IncludedAddableProgramsOfStudy)
                .Include(p => p.AddableConfigurations)
                .ThenInclude(p => p.ExcludedAddableProgramsOfStudy)
                .Include(p => p.AddableConfigurations)
                .ThenInclude(p => p.IncludedStackableProgramsOfStudy)
                .Include(p => p.AddableConfigurations)
                .ThenInclude(p => p.ExcludedStackableProgramsOfStudy)
                .Include(p => p.DeclarativeConfigurations)
                .ThenInclude(p => p.EligibilityRules)
                .OrderBy(p => p.Id)
                .AsNoTracking()
                .ToList();

            return programs.Count();
        }

        private int GetSomeProgramDetails()
        {
            var programDetails = 
                _sampleContext.AcademicProgramDetails
                .Take(500)
                .Include(p => p.FinancialAid)
                .OrderBy(p => p.Id)
                .AsNoTracking()
                .ToList();

            return programDetails.Count();
        }
    }
}
