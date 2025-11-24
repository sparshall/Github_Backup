using System;
using System.Text;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Providers;
using EA.Mulesoft.SampleProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.SampleProject.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class StudentControllerV2 : ControllerBase
    {
        private readonly IntDbContext _sampleContext;
        private readonly IStudentProviderV2 _studentProvider;

        private DateTime _startTime;
        private StringBuilder _resultsBuilder;

        public StudentControllerV2(IStudentProviderV2 studentProvider, IntDbContext dbContext)
        {
            _sampleContext = dbContext;
            _studentProvider = studentProvider;
            _studentProvider.SetCorrelationId(Guid.NewGuid().ToString());
        }

        [HttpPost("/Students")]
        public async Task<IActionResult> PostToDatabase([FromBody] StudentRequestOptionsV2 options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning PostToDatabase at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            options.Count = 500;
            options.Page = 1;
            //options.DeltaFrom = DateTime.Now.AddDays(-30);
            //options.DeltaTo = DateTime.Now;
            //options.api_datasource = "Workday";
            //options.api_datasource = "Azure";
            //options.AcademicLevel_id = "U";
            //options.StudentId = "492100,491888,497393,475599";

            var result = await _studentProvider.GetStudentsAsync(options, _sampleContext, GetStudentsCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            int number = GetSomeStudents();

            return Ok(_resultsBuilder.ToString());
        }

        [HttpPost("/Students/getbyids")]
        public async Task<IActionResult> GetStudentsByIdsMultipleTimes()
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning PostToDatabase at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            var studentIdList = new List<string>
            {
                "236969",
                "23718",
                "24064",
                "246283"
            };

            var resetSchema = true;
            var result = 0;
            var take = 2;

            while (studentIdList.Count > 0)
            {
                var currentIds = studentIdList.Take(Math.Min(take, studentIdList.Count)).ToList();
                studentIdList.RemoveAll(currentIds.Contains);
                var options = new StudentRequestOptionsV2();
                options.StudentId = string.Join(",", currentIds);

                result += await _studentProvider.GetStudentsAsync(options, _sampleContext, resetSchema: resetSchema);
                resetSchema = false;
            }

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        [HttpPost("/Students/housing")]
        public async Task<IActionResult> PostToDatabase([FromBody] StudentHousingRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning PostToDatabase at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            options.Count = options.Count > 0 ? options.Count : 500;
            options.Page = options.Page > 0 ? options.Page : 1;

            var result = await _studentProvider.GetStudentHousingAsync(options, _sampleContext, GetStudentsCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            return Ok(_resultsBuilder.ToString());
        }

        [HttpPost("/Students/immigration")]
        public async Task<IActionResult> PostToDatabase([FromBody] StudentImigrationRequestOptions options)
        {
            _startTime = DateTime.Now;
            _resultsBuilder = new StringBuilder($"Beginning PostToDatabase at {_startTime:yyyy-MM-dd HH:mm:ss}.\n");

            options.Count = options.Count > 0 ? options.Count : 500;
            options.Page = options.Page > 0 ? options.Page : 1;

            var result = await _studentProvider.GetStudentImigrationAsync(options, _sampleContext, GetStudentsCallback);

            _resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            _resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(_startTime).TotalMinutes, 1)} minutes ({Math.Round(endTime.Subtract(_startTime).TotalSeconds, 2)} seconds).");

            int number = GetSomeImmigration();

            return Ok(_resultsBuilder.ToString());
        }

        private int GetSomeStudents()
        {
            var students = _sampleContext
                .StudentsV2
                .Take(500)
                .Include(s => s.Biographic)
                .ThenInclude(b => b.LifeEvents)
                .Include(s => s.Biographic)
                .ThenInclude(s => s.FluentLanguages)
                .Include(s => s.Demographic)
                .ThenInclude(s => s.MilitaryService)
                .Include(s => s.FinancialAidRecordforStudentData)                
                .ThenInclude(f => f.AcademicRecordsforStudent)
                .ThenInclude(r => r.Registrations)
                .ThenInclude(c => c.Courses)
                .Include(s => s.FinancialAidRecordforStudentData)
                .ThenInclude(f => f.AcademicRecordsforStudent)
                .ThenInclude(r => r.StudentProgramofStudyRecords)
                .ThenInclude(s => s.EarnedCredentials)
                .Include(s => s.GovernmentIds)
                .Include(s => s.Name)
                .Include(s => s.Contact)
                .ThenInclude(s => s.Addresses)
                .ThenInclude(s => s.AddressUsage)
                .Include(s => s.StudentProfile)
                .Include(s => s.StudentFriendsandFamilyData)
                .ThenInclude(s => s.StudentProxyRelationshipTypes)
                .Include(s => s.StudentFriendsandFamilyData)
                .ThenInclude(s => s.NameFriendsAndFamily)
                .ThenInclude(s => s.LocalNameDetail)
                .Include(s => s.StudentFriendsandFamilyData)
                .ThenInclude(s => s.Contact)
                .ThenInclude(s => s.Addresses)
                .Include(s => s.StudentFriendsandFamilyData)
                .ThenInclude(s => s.Contact)
                .ThenInclude(s => s.EmailAddresses)
                .OrderBy(s => s.StudentId)
                .AsNoTracking()
                .ToList();


            return students.Count();
        }

        private int GetSomeImmigration()
        {
            var studentImmigration = _sampleContext
                .StudentImmigration
                .Skip(0)
                .Take(100)
                .AsNoTracking()
                .ToList();
            
            return studentImmigration.Count();
        }

        private void GetStudentsCallback()
        {
            var callbackTime = DateTime.Now;

            _resultsBuilder.AppendLine($"Callback invoked. Execution time: {Math.Round(callbackTime.Subtract(_startTime).TotalMinutes, 1)} minutes, {Math.Round(callbackTime.Subtract(_startTime).TotalSeconds, 2)} seconds.");
            _resultsBuilder.AppendLine($"\tCurrent Memory: {GC.GetTotalMemory(false) / 1024}KB. GCs Gen0:{GC.CollectionCount(0)} Gen1:{GC.CollectionCount(1)} Gen2:{GC.CollectionCount(2)}");
        }
    }
}
