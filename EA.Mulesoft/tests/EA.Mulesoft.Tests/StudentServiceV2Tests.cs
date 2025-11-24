using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Services;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Tests
{
    public class StudentServiceV2Tests : BaseTestSetup<StudentV2>
    {

        private readonly IStudentServiceV2 _testObject;
        private readonly Mock<IStudentHttpServiceV2> _mockHttpService;
        private readonly Mock<ILoggerWrapper<IStudentServiceV2>> _mockLogger;


        public StudentServiceV2Tests()
        {
            _mockHttpService = new Mock<IStudentHttpServiceV2>();
            _mockLogger = new Mock<ILoggerWrapper<IStudentServiceV2>>();
            var correlationIdManager = new Mock<ICorrelationIdManager>();
            _testObject = new StudentServiceV2(_mockLogger.Object, _mockHttpService.Object, correlationIdManager.Object);
        }

        [Fact]
        public async void GetStudentsAsync_Handles_Duplicate_Ids()
        {
            var students1 = new List<StudentV2>
            {
                new StudentV2 { StudentId = "a" },
                new StudentV2 { StudentId = "a" },
                new StudentV2 { StudentId = "b" },
                new StudentV2 { StudentId = "c" },
            };

            var students2 = new List<StudentV2>
            {
                new StudentV2 { StudentId = "b" },
                new StudentV2 { StudentId = "d" },
            };

            var requestOptions = new StudentRequestOptionsV2();
            _mockHttpService.Setup(x => x.GetStudentsAsync(requestOptions))
                .ReturnsAsync(
                    new StudentsResponseV2()
                    {
                        Data = students1,
                        Links = new Links() { Next = "next"}
                    }
                 );
            _mockHttpService.Setup(x => x.GetStudentsFromUrlAsync(It.IsAny<string>()))
               .ReturnsAsync(
                    new StudentsResponseV2()
                    {
                        Data = students2
                    }
                );

            var context = SetupDbContext();

            var result = await _testObject.GetStudentsAsync(requestOptions, context, ignoreDuplicates: true);

            _mockLogger.Verify(x => x.Warn(It.IsAny<string>()), Times.Exactly(2));

            Assert.Equal(4, result);
        }

        [Fact]
        public async void GetStudentsAsync_Fails_Duplicate_Ids()
        {
            var students1 = new List<StudentV2>
            {
                new StudentV2 { StudentId = "a" },
                new StudentV2 { StudentId = "a" },
                new StudentV2 { StudentId = "b" },
                new StudentV2 { StudentId = "c" },
            };

            var requestOptions = new StudentRequestOptionsV2();
            _mockHttpService.Setup(x => x.GetStudentsAsync(requestOptions))
                .ReturnsAsync(
                    new StudentsResponseV2()
                    {
                        Data = students1,
                    }
                 );

            var context = SetupDbContext();

            var result = await _testObject.GetStudentsAsync(requestOptions, context);

            _mockLogger.Verify(x => x.Fatal(It.IsAny<string>(), It.IsAny<Exception>()), Times.Once);

            Assert.Equal(-1, result);

        }

        [Fact]
        public async void GetStudentsAsync_Succeeds()
        {
            var students1 = new List<StudentV2>
            {
                new StudentV2 { StudentId = "a" },
            };

            var requestOptions = new StudentRequestOptionsV2();
            _mockHttpService.Setup(x => x.GetStudentsAsync(requestOptions))
                .ReturnsAsync(
                    new StudentsResponseV2()
                    {
                        Data = students1,
                    }
                 );

            var context = SetupDbContext();

            var result = await _testObject.GetStudentsAsync(requestOptions, context);

            _mockLogger.Verify(x => x.Warn(It.IsAny<string>()), Times.Never);

            Assert.Equal(1, result);
        }

    }
}
