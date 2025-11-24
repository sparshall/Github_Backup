using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Locations;
using EA.Mulesoft.Services;
using Moq;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class LocationServiceTests : BaseTestSetup<BaseLocation>
    {
        private readonly ILocationService _testObject;
        private readonly Mock<ILocationHttpService> _mockHttpService;
        private readonly Mock<ILoggerWrapper<ILocationService>> _mockLoggerWrapper;
        private readonly Mock<ICorrelationIdManager> _mockCorrelationIdManager;

        public LocationServiceTests()
        {
            _mockHttpService = new Mock<ILocationHttpService>();
            _mockLoggerWrapper = new Mock<ILoggerWrapper<ILocationService>>();
            _mockCorrelationIdManager = new Mock<ICorrelationIdManager>();

            _testObject = new LocationService(_mockLoggerWrapper.Object, _mockHttpService.Object, _mockCorrelationIdManager.Object);
        }

        [Fact]
        public async void GetAllBuildingsAsync_Succeeds_With_Valid_DbContext()
        {
            var context = SetupDbContext<Building>();

            Building[] singleResult = new[]
            {
                new Building
                {
                    BuildingId = "ABC123"
                }
            };

            _mockHttpService
                .Setup(x => x.GetAllBuildingsAsync())
                .ReturnsAsync(() => new BuildingsResponse { Data = singleResult, Meta = new Meta { PageNumber = 1, TotalPages = 2, TotalRecords = 20 } });

            await _testObject.GetBuildingsAsync(context, null, false, null);

            _mockLoggerWrapper.Verify(x => x.Warn(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async void GetAllFloorsAsync_Succeeds_With_Valid_DbContext()
        {
            var context = SetupDbContext<BuildingFloor>();

            BuildingFloor[] singleResult = new[]
            {
                new BuildingFloor
                {
                    BuildingId = "ABC123",
                    FloorId = "001"
                }
            };

            _mockHttpService
                .Setup(x => x.GetAllFloorsAsync())
                .ReturnsAsync(() => new BuildingFloorsResponse { Data = singleResult, Meta = new Meta { PageNumber = 1, TotalPages = 2, TotalRecords = 20 } });

            await _testObject.GetFloorsAsync(context, null);

            _mockLoggerWrapper.Verify(x => x.Warn(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async void GetAllRoomsAsync_Succeeds_With_Valid_DbContext()
        {
            var context = SetupDbContext<BuildingRoom>();

            BuildingRoom[] singleResult = new[]
            {
                new BuildingRoom
                {
                    BuildingId = "ABC123",
                    FloorId = "001",
                    RoomId = "1A"
                }
            };

            _mockHttpService
                .Setup(x => x.GetAllRoomsAsync())
                .ReturnsAsync(() => new BuildingRoomsResponse { Data = singleResult, Meta = new Meta { PageNumber = 1, TotalPages = 2, TotalRecords = 20 } });

            await _testObject.GetRoomsAsync(context, null);

            _mockLoggerWrapper.Verify(x => x.Warn(It.IsAny<string>()), Times.Never);
        }
    }
}
