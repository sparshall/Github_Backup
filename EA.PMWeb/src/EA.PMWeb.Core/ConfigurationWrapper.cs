using Microsoft.Extensions.Configuration;

namespace EA.PMWeb.Core
{
    public interface IConfigurationWrapper
    {
        TType GetConfigurationSection<TType>(string sectionName) where TType : class, new();
    }

    public class ConfigurationWrapper : IConfigurationWrapper
    {
        private readonly IConfiguration _configuration;

        public ConfigurationWrapper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public TType GetConfigurationSection<TType>(string sectionName) where TType : class, new()
        {
            var type = new TType();
            _configuration.GetSection(sectionName).Bind(type);
            return type;
        }
    }
}