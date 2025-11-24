using EA.PMWeb.Core.Models;

namespace EA.PMWeb.Core
{
    public interface IOptionsProvider
    {
        PMWebOptions GetConfiguredOptions();
    }

    public class OptionsProvider : IOptionsProvider
    {
        private readonly IConfigurationWrapper _configurationWrapper;

        public OptionsProvider(IConfigurationWrapper configurationWrapper)
        {
            _configurationWrapper = configurationWrapper;
        }
        public PMWebOptions GetConfiguredOptions()
        {
            return _configurationWrapper.GetConfigurationSection<PMWebOptions>("PMWeb");
        }
    }
}