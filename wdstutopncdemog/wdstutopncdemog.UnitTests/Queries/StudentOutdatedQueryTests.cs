using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.StudentsV2;
using Microsoft.EntityFrameworkCore;
using wdstutopncdemog.Data;
using wdstutopncdemog.Queries;

namespace wdstutopncdemog.UnitTests.Queries
{
    public class StudentOutdatedQueryTests
    {
        public List<AcademicPeriod> ACADEMIC_PERIODS = new List<AcademicPeriod>() 
        {
            new AcademicPeriod() { AcademicPeriodId = "ThisYearAcademicPeriod", StartDate = DateTime.Now.AddDays(-363).ToString("yyyy-MM-dd") },
            new AcademicPeriod() { AcademicPeriodId = "LastYearAcademicPeriod", StartDate = DateTime.Now.AddDays(-367).ToString("yyyy-MM-dd") },
        };

        IntDbContext _intDbContext = new IntDbContext(new DbContextOptionsBuilder<IntDbContext>().UseInMemoryDatabase("StudentOutdatedQueryTests").Options);

        StudentOutdatedQuery _studentOutdatedQuery; 

        public StudentOutdatedQueryTests() 
        {
            InitializeDatabase();
            SeedDatabase();

            _studentOutdatedQuery = new StudentOutdatedQuery(_intDbContext);
        }

        void SeedDatabase()
        {
            _intDbContext.AcademicPeriods.AddRange(ACADEMIC_PERIODS);
            _intDbContext.SaveChanges();
        }

        void InitializeDatabase()
        {
            if(_intDbContext.Database.IsInMemory())
                _intDbContext.Database.EnsureDeleted();
            else
                throw new Exception("Test database is not in memory");   
        }

        [Fact]
        public async Task IsOutdated_ReturnsTrueIfLastStudentAcademicPeriodIsMoreThanAYearOld() 
        {
            var profile = new StudentProfile() { LastAcademicPeriodId = "LastYearAcademicPeriod" };


            var result = await _studentOutdatedQuery.IsOutdated(profile);


            Assert.True(result);
        }

        [Fact]
        public async Task IsOutdated_ReturnsFalseIfLastStudentAcademicPeriodIsLessThanAYearOld() 
        {
            var profile = new StudentProfile() { LastAcademicPeriodId = "ThisYearAcademicPeriod" };


            var result = await _studentOutdatedQuery.IsOutdated(profile);


            Assert.False(result);
        }

        [Fact]
        public async Task IsOutdated_ReturnsFalseIfLastAcademicPeriodIsNullAndConferralDateIsWithinTheLastYear() 
        {
            var profile = new StudentProfile() { ConferralDate = DateTime.Now.AddDays(-363) };


            var result = await _studentOutdatedQuery.IsOutdated(profile);


            Assert.False(result);        
        }

        [Fact]
        public async Task IsOutdated_ReturnsTrueIfLastAcademicPeriodIsNullAndConferralDateIsMoreThanAYearOld()
        {
            var profile = new StudentProfile() { ConferralDate = DateTime.Now.AddDays(-367) };


            var result = await _studentOutdatedQuery.IsOutdated(profile);


            Assert.True(result);
        }

        [Fact]
        public async Task IsOutdated_ReturnsFalseIfLastAcademicPeriodAndConferralDateAreNullAndFirstAttendanceDateIsWithinTheLastYear()
        {
            var profile = new StudentProfile() { FirstAttendanceDate = DateTime.Now.AddDays(-363) };


            var result = await _studentOutdatedQuery.IsOutdated(profile);


            Assert.False(result);
        }

        [Fact]
        public async Task IsOutdated_ReturnsTrueIfLastAcademicPeriodAndConferralDateAreNullAndFirstAttendanceDateIsMoreThanAYearOld()
        {
            var profile = new StudentProfile() { FirstAttendanceDate = DateTime.Now.AddDays(-367) };


            var result = await _studentOutdatedQuery.IsOutdated(profile);


            Assert.True(result);
        }

        [Fact]
        public async Task IsOutdated_ReturnsFalseIfNeitherLastAcademicPeriodFirstAttendanceDateNorConferralDateIsAvailable()
        {
            var profile = new StudentProfile();


            var result = await _studentOutdatedQuery.IsOutdated(profile);


            Assert.False(result);
        }
    }
}
