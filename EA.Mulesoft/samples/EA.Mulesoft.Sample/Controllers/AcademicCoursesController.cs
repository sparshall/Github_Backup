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
    public class AcademicCoursesController : ControllerBase
    {
        private readonly IntDbContext _sampleContext;
        private readonly IAcademicCoursesProvider _coursesProvider;

        private DateTime _startTime;
        private StringBuilder _resultsBuilder;

        public AcademicCoursesController(IAcademicCoursesProvider coursesProvider, IntDbContext dbContext)
        {
            _sampleContext = dbContext;
            _coursesProvider = coursesProvider;
            _coursesProvider.SetCorrelationId(Guid.NewGuid().ToString());
        }

        [HttpPost]
        public async Task<IActionResult> PostToDatabase([FromBody] AcademicCoursesRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning PostToDatabase at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            options.Count = 500;
            options.Page = 1;

            //works as expected
            //options.StudentCourseId = "CRS_LAW-W74_520G,CRS_LAW-W74_521G";
            
            //works as expected
            //options.AcademicUnitId = "AU100040";

            //works as expected
            //options.AcademicLevelId = "U";

            //works as expected
            //options.CourseSubjectId = "PATH";

            //no records returned
            //options.AcademicUnitHierarchyId = "AUH100002";


            var result = await _coursesProvider.GetAcademicCoursesAsync(options, _sampleContext, GetStudentsCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            int number = GetSomeCourses();

            return Ok(_resultsBuilder.ToString());
        }

        private int GetSomeCourses()
        {
            var courses = _sampleContext
                .Courses
                .Include(c => c.CourseComponents)
                .Include(t => t.CourseTags)
                .Include(a => a.AcademicUnits)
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

