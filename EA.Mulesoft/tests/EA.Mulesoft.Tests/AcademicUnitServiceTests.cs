using System;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Services;
using Moq;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class AcademicUnitServiceTests : BaseTestSetup<AcademicUnit>
    {
        private readonly AcademicUnitRequestOptions _options;
        private readonly IAcademicUnitService _testObject;
        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly Mock<IAcademicUnitHttpService> _mockHttpService;
        private readonly Mock<ILoggerWrapper<IAcademicUnitService>> _mockLogger;

        private readonly AcademicUnit[] _singleResult = new[]
        {
            new AcademicUnit {
                OrganizationId = "ABC123"
            }
        };

        public AcademicUnitServiceTests()
        {
            _correlationIdManager = new CorrelationIdManager();
            _mockHttpService = new Mock<IAcademicUnitHttpService>();
            _mockLogger = new Mock<ILoggerWrapper<IAcademicUnitService>>();
            _testObject = new AcademicUnitService(_mockLogger.Object, _mockHttpService.Object, _correlationIdManager);

            _options = new AcademicUnitRequestOptions
            {
                EffectiveDate = DateTime.Now.AddDays(-5)
            };
        }

        [Fact]
        public async void GetAllAcademicUnitsAsync_Succeeds_With_Valid_DbContext()
        {
            var context = SetupDbContext();

            _mockHttpService
                .Setup(x => x.GetAllAcademicUnitsAsync(It.IsAny<AcademicUnitRequestOptions>()))
                .ReturnsAsync(() => new AcademicUnitsResponse { Data = _singleResult, Meta = new Meta { PageNumber = 1, TotalPages = 2, TotalRecords = 20 } });

            await _testObject.GetAcademicUnitsAsync(_options, context);

            _mockLogger.Verify(x => x.Warn(It.IsAny<string>()), Times.Never);
        }
    }
}
