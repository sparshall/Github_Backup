namespace EA.Mulesoft.Configuration
{
    public interface IMulesoftConfigurationProvider
    {
        MulesoftOptions GetConfiguredMulesoftOptions();
    }

    public class MulesoftConfigurationProvider : IMulesoftConfigurationProvider
    {
        public const string CONFIGURATION_SECTION_NAME = "Mulesoft";

        private readonly IConfigurationWrapper _configurationWrapper;

        public MulesoftConfigurationProvider(IConfigurationWrapper configurationWrapper)
        {
            _configurationWrapper = configurationWrapper;
        }

        public MulesoftOptions GetConfiguredMulesoftOptions()
        {
            return _configurationWrapper.GetConfigurationSection<MulesoftOptions>(CONFIGURATION_SECTION_NAME);
        }
    }
}
