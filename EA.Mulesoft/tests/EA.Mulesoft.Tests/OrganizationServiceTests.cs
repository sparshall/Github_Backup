using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Organizations;
using EA.Mulesoft.Services;
using Moq;
using Newtonsoft.Json;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class OrganizationServiceTests : BaseTestSetup<CostCenter>
    {
        private const string FILE_NAME = "./SampleData/OrganizationsResponse.json";

        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly IOrganizationService _testObject;
        private readonly Mock<IOrganizationHttpService> _mockHttpService;
        private readonly Mock<ILoggerWrapper<IOrganizationService>> _mockLogger;

        public OrganizationServiceTests()
        {
            _correlationIdManager = new CorrelationIdManager();
            _mockHttpService = new Mock<IOrganizationHttpService>();
            _mockLogger = new Mock<ILoggerWrapper<IOrganizationService>>();

            _testObject = new OrganizationService(_mockLogger.Object, _mockHttpService.Object, _correlationIdManager);
        }

        [Fact]
        public void OrganizationsResponse_Deserializes_Successfully()
        {
            var response = JsonConvert.DeserializeObject<OrganizationsResponse>(File.ReadAllText(FILE_NAME));

            Assert.Equal(30, response.Meta.ActualRecordsThisRequest);

            var firstResult = response.Data.First();
            Assert.NotNull(firstResult);
            Assert.NotNull(firstResult.Hierarchy);

            var serializedResult = JsonConvert.SerializeObject(firstResult);
            Assert.True(!string.IsNullOrEmpty(serializedResult));
        }

        [Fact]
        public async Task GetCostCenterWorktagsAsync_Succeeds_With_Empty_Options()
        {
            var context = SetupDbContext<CostCenter>();

            var options = new CostCenterWorktagsRequestOptions();

            var result = await _testObject.GetCostCenterWorktagsAsync(options, context);

            Assert.True(result >= 0);
        }
    }
}
