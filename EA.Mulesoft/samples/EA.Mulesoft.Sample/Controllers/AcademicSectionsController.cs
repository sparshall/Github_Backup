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
    public class AcademicSectionsController : ControllerBase
    {
        private readonly IntDbContext _sampleContext;
        private readonly IAcademicSectionsProvider _sectionsProvider;

        private DateTime _startTime;
        private StringBuilder _resultsBuilder;

        public AcademicSectionsController(IAcademicSectionsProvider sectionsProvider, IntDbContext dbContext)
        {
            _sampleContext = dbContext;
            _sectionsProvider = sectionsProvider;
            _sectionsProvider.SetCorrelationId(Guid.NewGuid().ToString());
        }

        [HttpPost]
        public async Task<IActionResult> PostToDatabase([FromBody] AcademicSectionsRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning PostToDatabase at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            options.Count = 500;
            options.Page = 1;

            //works as expected
            //options.StartDate = DateTime.Now.AddDays(-15);
            //options.EndDate = DateTime.Now;

            //works as expected
            //options.StudentCourseId = "CRS_PSYCH_441";

            //works as expected
            //options.StudentCourseSectionId = "SEC_197405_PSYCH_441_01_S";

            //doesnt appear to work correctly.
            //options.LocationId = "00209-0A-00010";

            //options.StudentCourseSectionId = "SEC_197405_PSYCH_441_01_S,SEC_197405_PSYCH_461_01_S";
            //options.AcademicPeriodId = "Fall_2016,Spring_2017";



            //var opt2 = new AcademicSectionsRequestOptions();

            var result = await _sectionsProvider.GetAcademicSectionsAsync(options, _sampleContext, GetStudentsCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            int number = GetSomeSections();

            return Ok(_resultsBuilder.ToString());
        }

        private int GetSomeSections()
        {
            var courses = _sampleContext
                .Sections
                .Include(a => a.SectionAcademicUnits)
                .Include(i=>i.InstructorRoleAssignments)
                .ThenInclude(assign => assign.AssigneesToAdd)
                .Include(c => c.SectionComponents)
                .AsNoTracking()
                .ToList();


            return courses.Count();
        }

        private void GetStudentsCallback()
        {
            var callbackTime = DateTime.Now;

            _resultsBuilder.AppendLine($"Callback invoked. Execution time: {Math.Round(callbackTime.Subtract(_startTime).TotalMinutes, 1)} minutes, {Math.Round(callbackTime.Subtract(_startTime).TotalSeconds, 2)} seconds.");
            _resultsBuilder.AppendLine($"\tCurrent Memory: {GC.GetTotalMemory(false) / 1024}KB. GCs Gen0:{GC.CollectionCount(0)} Gen1:{GC.CollectionCount(1)} Gen2:{GC.CollectionCount(2)}");
        }
    }
}

