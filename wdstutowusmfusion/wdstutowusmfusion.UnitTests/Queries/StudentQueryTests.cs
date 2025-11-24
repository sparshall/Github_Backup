using wdstutowusmfusion.Data;
using wdstutowusmfusion.Queries;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.StudentsV2;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace wdstutowusmfusion.UnitTests.Queries
{
    public class StudentQueryTests
    {
        Mock<IStudentIdsToBuildQuery> _studentIdsToBuildQuery = new Mock<IStudentIdsToBuildQuery>();

        IntDbContext _intDbContext = new IntDbContext(new DbContextOptionsBuilder<IntDbContext>().UseInMemoryDatabase("StudentQueryTests").Options);

        StudentQuery _studentQuery;

        public StudentQueryTests()
        {
            if (_intDbContext.Database.IsInMemory())
                _intDbContext.Database.EnsureDeleted();
            else
                throw new Exception("Test database was not in memory");

            _studentQuery = new StudentQuery(_studentIdsToBuildQuery.Object, _intDbContext);
        }

        #region HasAny

        [Fact]
        public async Task HasAny_ReturnsTrueIfRecordsExist()
        {
            var student = DefaultStudent("Student 1");
            AddToDatabase(student);

            _studentIdsToBuildQuery.Setup(x => x.GetAllStudentIdsToBuild())
                .Returns(new List<string> { student.StudentId });

            var hasAny = await _studentQuery.HasAny(skip: 0);


            Assert.True(hasAny);
        }

        [Fact]
        public async Task HasAny_ReturnsFalseIfNoRecordsExist()
        {
            _intDbContext.Students.RemoveRange(_intDbContext.Students);
            _intDbContext.SaveChanges();


            _studentIdsToBuildQuery.Setup(x => x.GetAllStudentIdsToBuild())
                .Returns(new List<string> { });

            var hasAny = await _studentQuery.HasAny(skip: 0);


            Assert.False(hasAny);
        }

        [Fact]
        public async Task HasAny_ReturnsFalseIfNoMoreRecordsExist()
        {
            var student1 = DefaultStudent("Student 1");
            var student2 = DefaultStudent("Student 2");
            AddToDatabase(student1, student2);

            _studentIdsToBuildQuery.Setup(x => x.GetAllStudentIdsToBuild())
                .Returns(new List<string> { student1.StudentId, student2.StudentId });


            var hasAny = await _studentQuery.HasAny(skip: 2);


            Assert.False(hasAny);
        }

        #endregion HasAny

        #region Get

        [Fact]
        public async Task Get_ReturnsBatchOfStudentsMatchingStudentIdsToBuild()
        {
            var student1 = DefaultStudent("Student 1");
            var student2 = DefaultStudent("Student 2");
            var student3 = DefaultStudent("Student 3");
            AddToDatabase(student1, student2, student3);

            _studentIdsToBuildQuery.Setup(x => x.GetAllStudentIdsToBuild())
                .Returns(new List<string> { student1.StudentId, student2.StudentId, student3.StudentId });


            var students = await _studentQuery.Get(skip: 0, take: 2);


            Assert.Equal(2, students.Count());
            Assert.Contains(student1.StudentId, students.Select(s => s.StudentId));
            Assert.Contains(student2.StudentId, students.Select(s => s.StudentId));
        }

        [Fact]
        public async Task Get_UsesSkipCorrectly()
        {
            var student1 = DefaultStudent("Student 1");
            var student2 = DefaultStudent("Student 2");
            var student3 = DefaultStudent("Student 3");
            AddToDatabase(student1, student2, student3);

            _studentIdsToBuildQuery.Setup(x => x.GetAllStudentIdsToBuild())
                .Returns(new List<string> { student1.StudentId, student2.StudentId, student3.StudentId });

            var students = await _studentQuery.Get(skip: 1, take: 2);


            Assert.Equal(2, students.Count());
            Assert.Contains(student2.StudentId, students.Select(s => s.StudentId));
            Assert.Contains(student3.StudentId, students.Select(s => s.StudentId));
        }

        [Fact]
        public async Task Get_ReturnsEmptyListIfNoMoreStudentsExist()
        {
            var student1 = DefaultStudent("Student 1");
            var student2 = DefaultStudent("Student 2");
            AddToDatabase(student1, student2);

            _studentIdsToBuildQuery.Setup(x => x.GetAllStudentIdsToBuild())
                .Returns(new List<string> { student1.StudentId, student2.StudentId });

            var students = await _studentQuery.Get(skip: 2, take: 1);


            Assert.Empty(students);
        }

        [Fact]
        public async Task Get_DoesNotReturnStudentsNotInTheStudentIdsToBuildList() 
        {
            var student1 = DefaultStudent("Student 1");
            var student2 = DefaultStudent("Student 2");
            var student3 = DefaultStudent("Student 3");
            AddToDatabase(student1, student2, student3);

            _studentIdsToBuildQuery.Setup(x => x.GetAllStudentIdsToBuild())
                .Returns(new List<string> { student1.StudentId, student2.StudentId });

            var students = await _studentQuery.Get(skip: 0, take: 3);


            Assert.Equal(2, students.Count());
        }

        [Fact]
        public async Task Get_CachesTheStudentIdsFromTheStudentIdsToBuildQuery() 
        {

            var student1 = DefaultStudent("Student 1");
            var student2 = DefaultStudent("Student 2");
            var student3 = DefaultStudent("Student 3");
            AddToDatabase(student1, student2, student3);

            _studentIdsToBuildQuery.SetupSequence(x => x.GetAllStudentIdsToBuild())
                .Returns(new List<string> { student1.StudentId, student2.StudentId, student3.StudentId })
                .Returns(new List<string> { });


            var firstRun = await _studentQuery.Get(skip: 0, take: 3);
            var studentsFromCachedRun = await _studentQuery.Get(skip: 0, take: 3);


            _studentIdsToBuildQuery.Verify(x => x.GetAllStudentIdsToBuild(), Times.Once);
            Assert.Equal(3, studentsFromCachedRun.Count());
        }

        [Fact]
        public async Task Get_IncludesOnlyOneStudentIfReturnedStudentIdsAreNotDistinct() 
        {
            var student1 = DefaultStudent("Student 1");
            AddToDatabase(student1);

            _studentIdsToBuildQuery.Setup(x => x.GetAllStudentIdsToBuild())
                .Returns(new List<string> { student1.StudentId, student1.StudentId, student1.StudentId, student1.StudentId });

            
            var students = await _studentQuery.Get(skip: 0, take: 2);


            Assert.Equal(1, students.Count());
        }

        #endregion Get
        StudentV2 DefaultStudent(string studentId) =>
            new StudentV2
            {
                StudentId = studentId,
                StudentProfile = new StudentProfile() { IsActive = true, IsCurrent = true },
                PrimaryAffiliation = "Student"
            };

        void AddToDatabase(params StudentV2[] students)
        {
            _intDbContext.Students.AddRange(students);
            _intDbContext.SaveChanges();
        }
    }
}
