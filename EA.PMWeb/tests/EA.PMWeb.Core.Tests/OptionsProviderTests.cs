using EA.PMWeb.Core.Models;
using Moq;
using Xunit;

namespace EA.PMWeb.Core.Tests
{
    public class OptionsProviderTests
    {
        private readonly OptionsProvider _testObject;
        private readonly Mock<IConfigurationWrapper> _mockConfigurationWrapper;

        public OptionsProviderTests()
        {
            _mockConfigurationWrapper = new Mock<IConfigurationWrapper>();
            _testObject = new OptionsProvider(_mockConfigurationWrapper.Object);
        }

        [Fact]
        public void GetConfiguredOptions_Returns_Options_From_Wrapper()
        {
            var sectionName = "PMWeb";
            var expected = new PMWebOptions();
            _mockConfigurationWrapper.Setup(x => x.GetConfigurationSection<PMWebOptions>(sectionName))
                .Returns(expected);

            var actual = _testObject.GetConfiguredOptions();

            _mockConfigurationWrapper.Verify(x => x.GetConfigurationSection<PMWebOptions>(sectionName), Times.Once);
            _mockConfigurationWrapper.Verify(x => x.GetConfigurationSection<PMWebOptions>(It.IsAny<string>()),
                Times.Once);

            Assert.Same(expected, actual);
        }
    }

  
}
