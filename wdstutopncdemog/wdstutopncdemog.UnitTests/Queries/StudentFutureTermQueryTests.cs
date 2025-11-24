using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.StudentsV2;
using Microsoft.EntityFrameworkCore;
using wdstutopncdemog.Data;
using wdstutopncdemog.Queries;

namespace wdstutopncdemog.UnitTests.Queries
{
    public class StudentFutureTermQueryTests
    {
        AcademicPeriod Fall2023 = new AcademicPeriod() { AcademicPeriodId = "Fall_2023", StartDate = "2023-08-21", StandardStartDate = "2023-08-26", StandardEndDate = "2023-12-15" };
        AcademicPeriod Spring2024 = new AcademicPeriod() { AcademicPeriodId = "Spring_2024", StartDate = "2024-01-08", StandardStartDate = "2024-01-06", StandardEndDate = "2024-05-10" };
        AcademicPeriod Summer2024 = new AcademicPeriod() { AcademicPeriodId = "Summer_2024", StartDate = "2024-05-24", StandardStartDate = "2024-05-22", StandardEndDate = "2024-08-24" };
        AcademicPeriod Fall2024 = new AcademicPeriod() { AcademicPeriodId = "Fall_2024", StartDate = "2024-08-21", StandardStartDate = "2024-08-26", StandardEndDate = "2024-12-15" };

        List<AcademicPeriod> ACADEMIC_PERIODS => new List<AcademicPeriod>() 
        {
            Fall2023,
            Summer2024,
            Spring2024,
            Fall2024
        };

        IntDbContext _intDbContext = new IntDbContext(new DbContextOptionsBuilder<IntDbContext>().UseInMemoryDatabase("StudentFutureTermQueryTests").Options);

        StudentFutureTermQuery _query;

        public StudentFutureTermQueryTests()
        {
            InitializeDatabase();
            SeedDatabase();

            _query = new StudentFutureTermQuery(_intDbContext);
        }

        void InitializeDatabase()
        {
            if (_intDbContext.Database.IsInMemory())
                _intDbContext.Database.EnsureDeleted();
            else
                throw new Exception("Test database is not in memory!");
        }

        void SeedDatabase() 
        {
            _intDbContext.AcademicPeriods.AddRange(ACADEMIC_PERIODS);
            _intDbContext.SaveChanges();
        }

        [Fact]
        public async Task GetStartDate_ReturnsAcademicPeriodStartDateThatMatchesTheStandardStartDate()
        {
            var student = DefaultStudent(declareDate: Spring2024.StandardStartDate);

            
            var startDate = await _query.GetStartDate(student);


            Assert.Equal(DateTimeOffset.Parse(Spring2024.StartDate), startDate);
        }

        [Fact]
        public async Task GetStartDate_ReturnsAcademicPeriodWithinDateRangeIfDoesNotExactlyMatchStandardStartDate() 
        {
            var student = DefaultStudent(declareDate: "2024-01-07");

            
            var startDate = await _query.GetStartDate(student);
        

            Assert.Equal(DateTimeOffset.Parse(Spring2024.StartDate), startDate);
        }

        [Fact]
        public async Task GetStartDate_ReturnsNullIfNoAcademicPeriodMatches() 
        {
            var student = DefaultStudent(declareDate: "2024-01-01");

            
            var startDate = await _query.GetStartDate(student);


            Assert.Null(startDate);
        }

        [Fact]
        public async Task GetStartDate_ReturnsNullIfNoFinancialAidRecordsAreAvailable() 
        {
            var student = new StudentV2();


            var startDate = await _query.GetStartDate(student);


            Assert.Null(startDate);
        }

        [Fact]
        public async Task GetStartDate_ReturnsFollowingFallAcademicPeriodIfASummerAcademicPeriodIsIndicated() 
        {
            var student = DefaultStudent(declareDate: Summer2024.StandardStartDate);


            var startDate = await _query.GetStartDate(student);


            Assert.Equal(DateTimeOffset.Parse(Fall2024.StartDate), startDate);
        }

        StudentV2 DefaultStudent(string declareDate)
        {
            var primaryProgramOfStudyId = "Some Program Of Study";
            var primaryAcademicRecordId = "Some Academic Record";

            var profile = new StudentProfile() { PrimaryAcademicRecordId = primaryAcademicRecordId, PrimaryProgramofStudyId = primaryProgramOfStudyId };

            var student = new StudentV2();
            student.StudentProfile = profile;

            student.FinancialAidRecordforStudentData = new List<FinancialAidRecordforStudentData>() 
            {
                new FinancialAidRecordforStudentData() 
                { 
                    AcademicRecordsforStudent = new List<AcademicRecordsforStudent>()
                    {
                        new AcademicRecordsforStudent() 
                        {
                            StudentRecordId = primaryAcademicRecordId,
                            StudentProgramofStudyRecords = new List<StudentProgramofStudy>()
                            {
                                new StudentProgramofStudy() { ProgramofStudy_id = primaryProgramOfStudyId,  DeclareDate = declareDate }
                            } 
                        }
                    } 
                },
            };

            return student;
        }

    }
}
