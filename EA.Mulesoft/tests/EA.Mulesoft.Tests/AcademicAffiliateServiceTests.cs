using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using Moq;

namespace EA.Mulesoft.Tests
{
    public class AcademicAffiliateServiceTests : BaseTestSetup<AcademicAffiliate>
    {
        private readonly IAcademicAffiliateService _testObject;
        private readonly Mock<IAcademicAffiliateHttpService> _mockHttpService;
        private readonly Mock<ILoggerWrapper<IAcademicAffiliateService>> _mockLogger;

        private readonly AcademicAffiliate[] _singleResult = new[]
        {
            new AcademicAffiliate {
                UniversalId = "123",
                WorkerId = "123"
            }
        };

        public AcademicAffiliateServiceTests()
        {
            _mockHttpService = new Mock<IAcademicAffiliateHttpService>();
            _mockLogger = new Mock<ILoggerWrapper<IAcademicAffiliateService>>();
            _testObject = new AcademicAffiliateService(_mockLogger.Object, _mockHttpService.Object);
        }

        [Fact]
        public async void GetAllAcademicAffiliatesAsync_Returns_Valid_AcademicAffiliates()
        {
            var expected = new AcademicAffiliatesResponse();

            _mockHttpService.Setup(x => x.GetAllAcademicAffiliatesAsync()).ReturnsAsync(expected);

            var actual = await _testObject.GetAcademicAffiliatesAsync();

            _mockHttpService.Verify(x => x.GetAllAcademicAffiliatesAsync(), Times.Once);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public async void GetAllAcademicAffiliatesAsync_Succeeds_With_Valid_DbContext()
        {
            var context = SetupDbContext();

            _mockHttpService
                .Setup(x => x.GetAllAcademicAffiliatesAsync())
                .ReturnsAsync(() => new AcademicAffiliatesResponse { Data = _singleResult, Meta = new Meta { PageNumber = 1, TotalPages = 2, TotalRecords = 20 } });

            await _testObject.GetAcademicAffiliatesAsync(context);

            _mockLogger.Verify(x => x.Warn(It.IsAny<string>()), Times.Never);
        }
    }
}
