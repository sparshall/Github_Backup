using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using wdstutowusmfusion.Data;
using wdstutowusmfusion.Models;
using wdstutowusmfusion.Options;

namespace wdstutowusmfusion.UnitTests.Data
{
    public class StudentLastActiveTableTests
    {
        const int GRACE_PERIOD_WINDOW_IN_DAYS = 30;

        AuxDbContext _auxDbContext = new AuxDbContext(new DbContextOptionsBuilder<AuxDbContext>().UseInMemoryDatabase("StudentLastActiveTableTests").Options);

        IOptions<DRAFileIOOptions> _fileOptions = Microsoft.Extensions.Options.Options.Create(new DRAFileIOOptions { GracePeriodWindowInDays = GRACE_PERIOD_WINDOW_IN_DAYS });

        StudentLastActiveTable _studentLastActiveTable;

        public StudentLastActiveTableTests()
        {
            if (_auxDbContext.Database.IsInMemory())
                _auxDbContext.Database.EnsureDeleted();
            else
                throw new Exception("Test AuxDbContext was not in memory!");

            _studentLastActiveTable = new StudentLastActiveTable(_fileOptions, _auxDbContext);
        }


        #region GetStudentsInGracePeriod

        [Fact]
        public void GetStudentsInGracePeriod_ReturnsStudentsLastActiveWithinTheGracePeriod()
        {
            var studentOnGracePeriodBoundary = new StudentTimeLastActiveRow() { StudentId = "Student On Grace Period Boundary", TimeLastActive = DateTime.UtcNow.Date.AddDays(-GRACE_PERIOD_WINDOW_IN_DAYS) };
            var studentEarlierThanGracePeriodBoundary = new StudentTimeLastActiveRow() { StudentId = "Student Updated Before The Grace Period Boundary", TimeLastActive = DateTime.UtcNow.Date.AddDays(-1).AddDays(-GRACE_PERIOD_WINDOW_IN_DAYS) };
            var studentAfterGracePeriodBoundary = new StudentTimeLastActiveRow() { StudentId = "Student Updated After The Grace Period Boundary", TimeLastActive = DateTime.UtcNow.Date.AddDays(1).AddDays(-GRACE_PERIOD_WINDOW_IN_DAYS) };

            AddRowToDatabase(studentOnGracePeriodBoundary);
            AddRowToDatabase(studentEarlierThanGracePeriodBoundary);
            AddRowToDatabase(studentAfterGracePeriodBoundary);


            var studentsInGracePeriod = _studentLastActiveTable.GetStudentsInGracePeriod();


            Assert.Contains("Student On Grace Period Boundary", studentsInGracePeriod);
            Assert.Contains("Student Updated After The Grace Period Boundary", studentsInGracePeriod);
            Assert.DoesNotContain("Student Updated Before The Grace Period Boundary", studentsInGracePeriod);
        }

        [Fact]
        public void GetStudentsInGracePeriod_ReturnsEmptyListIfNoStudentsLastUpdatedAfterTheGracePeriodWindow()
        {
            var studentUpdatedAfterGracePeriodBoundary = new StudentTimeLastActiveRow() { StudentId = "Student Updated Before Grace Period Boundary", TimeLastActive = DateTime.UtcNow.Date.AddDays(-1).AddDays(-GRACE_PERIOD_WINDOW_IN_DAYS) };

            AddRowToDatabase(studentUpdatedAfterGracePeriodBoundary);


            var studentsInGracePeriod = _studentLastActiveTable.GetStudentsInGracePeriod();


            Assert.Empty(studentsInGracePeriod);
        }

        #endregion GetStudentsInGracePeriod



        #region SaveActiveStudents

        [Fact]
        public void SaveActiveStudents_AddsNewStudentTimeLastActiveRows()
        {
            var studentIds = new List<string> { "Student 1", "Student 2", "Student 3" };


            _studentLastActiveTable.SaveActiveStudents(studentIds);


            var studentTimeLastActiveRows = _auxDbContext.StudentTimeLastActiveRows.ToList();
            
            Assert.Equal(3, studentTimeLastActiveRows.Count);
            foreach (var studentId in studentIds)
            {
                var row = Assert.Single(studentTimeLastActiveRows.Where(s => s.StudentId == studentId));
                Assert.True(IsApproximatelyNow(row.TimeLastActive));
            }
        }

        [Fact]
        public void SaveActiveStudents_OverwritesExistingRecord() 
        {
            _auxDbContext.StudentTimeLastActiveRows.Add(new StudentTimeLastActiveRow() { StudentId = "Student 1", TimeLastActive = DateTimeOffset.MinValue });
            _auxDbContext.SaveChanges();


            _studentLastActiveTable.SaveActiveStudents(new List<string> { "Student 1" });


            var studentTimeLastActiveRows = _auxDbContext.StudentTimeLastActiveRows.ToList();
            Assert.Single(studentTimeLastActiveRows);
        }


        #endregion SaveActiveStudents

        #region Helpers
        
        bool IsApproximatelyNow(DateTimeOffset timeLastActive)
        {
            var now = DateTimeOffset.UtcNow;
            var difference = now - timeLastActive;
            return difference.TotalSeconds < 1;
        }

        void AddRowToDatabase(StudentTimeLastActiveRow row)
        {
            _auxDbContext.Add(row);
            _auxDbContext.SaveChanges();
        }

        #endregion Helpers
    }
}
