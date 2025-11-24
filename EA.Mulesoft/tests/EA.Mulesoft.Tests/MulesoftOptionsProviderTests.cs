using EA.Mulesoft.Configuration;
using EA.Mulesoft.Models;
using Moq;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class MulesoftConfigurationProviderTests
    {
        private readonly MulesoftConfigurationProvider _testObject;
        private readonly Mock<IConfigurationWrapper> _mockConfigurationWrapper;

        public MulesoftConfigurationProviderTests()
        {
            _mockConfigurationWrapper = new Mock<IConfigurationWrapper>();
            _testObject = new MulesoftConfigurationProvider(_mockConfigurationWrapper.Object);
        }

        [Fact]
        public void GetConfiguredMulesoftOptions_Returns_Options_From_Wrapper()
        {
            var sectionName = MulesoftConfigurationProvider.CONFIGURATION_SECTION_NAME;
            var expected = new MulesoftOptions();
            _mockConfigurationWrapper.Setup(x => x.GetConfigurationSection<MulesoftOptions>(sectionName))
                .Returns(expected);

            var actual = _testObject.GetConfiguredMulesoftOptions();

            _mockConfigurationWrapper.Verify(x => x.GetConfigurationSection<MulesoftOptions>(sectionName), Times.Once);
            _mockConfigurationWrapper.Verify(x => x.GetConfigurationSection<MulesoftOptions>(It.IsAny<string>()),
                Times.Once);

            Assert.Same(expected, actual);
        }
    }
}