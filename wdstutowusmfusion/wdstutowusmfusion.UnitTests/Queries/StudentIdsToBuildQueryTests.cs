using Moq;
using wdstutowusmfusion.Queries;

namespace wdstutowusmfusion.UnitTests.Queries
{
    public class StudentIdsToBuildQueryTests
    {
        Mock<IActiveStudentIdsQuery> _activeStudentIdsQuery = new Mock<IActiveStudentIdsQuery>();
        Mock<IStudentLastActiveTable> _studentsLastActiveTable = new Mock<IStudentLastActiveTable>();

        StudentIdsToBuildQuery _studentIdsToBuildQuery;

        public StudentIdsToBuildQueryTests()
        {
            _studentIdsToBuildQuery = new StudentIdsToBuildQuery(_activeStudentIdsQuery.Object, _studentsLastActiveTable.Object);
        }

        [Fact]
        public void Get_ReturnsStudentsFromActiveStudentIdsQuery() 
        {
            var students = new List<string> { "Student 1", "Student 2" };
            _activeStudentIdsQuery.Setup(x => x.Get())
                .Returns(students);

         
            var result = _studentIdsToBuildQuery.GetAllStudentIdsToBuild();

            
            Assert.Equal(students, result);
        }

        [Fact]
        public void Get_SavesActiveIdsToStudentsLastActiveTable() 
        {
            var students = new List<string> { "Student 1", "Student 2" };
            _activeStudentIdsQuery.Setup(x => x.Get())
                .Returns(students);


            _studentIdsToBuildQuery.GetAllStudentIdsToBuild();


            _studentsLastActiveTable.Verify(x => x.SaveActiveStudents(students), Times.Once);
        }

        [Fact]
        public void Get_ReturnsStudentsInGracePeriodFromStudentsLastActiveTable()
        {
            _studentsLastActiveTable.Setup(x => x.GetStudentsInGracePeriod())
                .Returns(new List<string>() { "Student 3", "Student 4" });


            var result = _studentIdsToBuildQuery.GetAllStudentIdsToBuild();


            Assert.Equal(new List<string>() { "Student 3", "Student 4" }, result);
        }

        [Fact]
        public void Get_ReturnsStudentsFromBothQueries()
        {
            _activeStudentIdsQuery.Setup(x => x.Get())
                .Returns(new List<string>() { "Student 1", "Student 2" });

            _studentsLastActiveTable.Setup(x => x.GetStudentsInGracePeriod())
                .Returns(new List<string>() { "Student 3", "Student 4" });


            var result = _studentIdsToBuildQuery.GetAllStudentIdsToBuild();


            Assert.Equal(new List<string>() { "Student 1", "Student 2", "Student 3", "Student 4" }, result);
        }

        [Fact]
        public void Get_ReturnsOnlyUniqueStudentIds() 
        {
            _activeStudentIdsQuery.Setup(x => x.Get())
                .Returns(new List<string>() { "Student 1", "Student 2" });

            _studentsLastActiveTable.Setup(x => x.GetStudentsInGracePeriod())
                .Returns(new List<string>() { "Student 2", "Student 3" });


            var result = _studentIdsToBuildQuery.GetAllStudentIdsToBuild();


            Assert.Equal(new List<string>() { "Student 1", "Student 2", "Student 3" }, result);
        }

        [Fact]
        public void Get_ReturnsStudentIdsInAlphabeticalOrder()
        {
            _activeStudentIdsQuery.Setup(x => x.Get())
                .Returns(new List<string>() { "Student 2", "Student 1" });

            _studentsLastActiveTable.Setup(x => x.GetStudentsInGracePeriod())
                .Returns(new List<string>() { "Student 3", "Student 4" });


            var result = _studentIdsToBuildQuery.GetAllStudentIdsToBuild();


            Assert.Equal(new List<string>() { "Student 1", "Student 2", "Student 3", "Student 4" }, result);
        }
    }
}
