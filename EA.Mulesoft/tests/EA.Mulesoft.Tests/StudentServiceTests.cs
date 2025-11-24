using System;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Services;
using Moq;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class StudentServiceTests : BaseTestSetup<Student>
    {
        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly StudentRequestOptions _options;
        private readonly IStudentService _testObject;
        private readonly Mock<IStudentHttpService> _mockHttpService;
        private readonly Mock<ILoggerWrapper<IStudentService>> _mockLogger;

        private readonly Student[] _singleResult = new[]
        {
            new Student {
                StudentId = "ABC123"
            }
        };

        public StudentServiceTests()
        {
            _correlationIdManager = new CorrelationIdManager();
            _mockHttpService = new Mock<IStudentHttpService>();
            _mockLogger = new Mock<ILoggerWrapper<IStudentService>>();
            _testObject = new StudentService(_mockLogger.Object, _mockHttpService.Object, _correlationIdManager);

            _options = new StudentRequestOptions
            {
                DeltaFrom = DateTime.Now.AddDays(-5),
                DeltaTo = DateTime.Now
            };
        }

        [Fact]
        public async void GetStudentsAsync_Succeeds_With_Valid_DbContext()
        {
            var context = SetupDbContext();

            _mockHttpService
                .Setup(x => x.GetStudentsAsync(It.IsAny<StudentRequestOptions>()))
                .ReturnsAsync(() => new StudentsResponse { Data = _singleResult, Meta = new Meta { PageNumber = 1, TotalPages = 2, TotalRecords = 20 } });

            await _testObject.GetStudentsAsync(_options, context);

            _mockLogger.Verify(x => x.Warn(It.IsAny<string>()), Times.Never);
        }
    }
}
