using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.StudentsV2;
using Microsoft.EntityFrameworkCore;
using wdstutowusmfusion.Data;
using wdstutowusmfusion.Queries;

namespace wdstutowusmfusion.UnitTests.Queries
{
    public class ActiveStudentIdsQueryTests
    {
        IntDbContext _intDbContext = new IntDbContext(new DbContextOptionsBuilder<IntDbContext>().UseInMemoryDatabase("ActiveStudentIdsQueryTests").Options);

        ActiveStudentIdsQuery _activeStudentIdsQuery;

        public ActiveStudentIdsQueryTests()
        {
            _activeStudentIdsQuery = new ActiveStudentIdsQuery(_intDbContext);
        }

        [Fact]
        public void Get_ReturnsStudentsFromIntDbContext()
        {
            var student1 = DefaultStudent();
            var student2 = DefaultStudent();
            AddToDatabase(student1);
            AddToDatabase(student2);


            var studentIds = _activeStudentIdsQuery.Get();


            Assert.Single(studentIds.Where(s => s == student1.StudentId));
            Assert.Single(studentIds.Where(s => s == student2.StudentId));
        }

        [Fact]
        public void Get_DoesNotReturnStudentsWhoAreNotGraduate() 
        {
            var student1 = DefaultStudent();
            var student2 = DefaultStudent();
            student2.StudentProfile.PrimaryAcademicLevel_id = "U";
            AddToDatabase(student1);
            AddToDatabase(student2);


            var studentIds = _activeStudentIdsQuery.Get();


            Assert.Single(studentIds.Where(s => s == student1.StudentId));
            Assert.Empty(studentIds.Where(s => s == student2.StudentId));
        }

        [Fact]
        public void Get_DoesNotReturnStudentsWhoAreNotFullTime()
        {
            var student1 = DefaultStudent();
            var student2 = DefaultStudent();
            student2.StudentProfile.LoadStatus = "Any other value";
            AddToDatabase(student1);
            AddToDatabase(student2);


            var studentIds = _activeStudentIdsQuery.Get();


            Assert.Single(studentIds.Where(s => s == student1.StudentId));
            Assert.Empty(studentIds.Where(s => s == student2.StudentId));
        }

        StudentV2 DefaultStudent(string? studentId = null)
        {
            return new StudentV2
            {
                StudentProfile = new StudentProfile()
                {
                    PrimaryAcademicLevel_id = "G",
                    LoadStatus = "Full-Time",
                },
                StudentId = studentId ?? Guid.NewGuid().ToString(),
            };
        }

        void AddToDatabase(StudentV2 student)
        {
            _intDbContext.Add(student);
            _intDbContext.SaveChanges();
        }

    }
}
