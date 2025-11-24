
using Microsoft.Extensions.Configuration;

namespace EA.Mulesoft
{
    public interface IConfigurationWrapper
    {
        TType GetConfigurationSection<TType>(string sectionName) where TType : class, new();
        string GetConfigurationValue(string key);
    }

    public class ConfigurationWrapper : IConfigurationWrapper
    {
        private readonly IConfiguration _configuration;

        public ConfigurationWrapper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public TType GetConfigurationSection<TType>(string sectionName)
            where TType : class, new()
        {
            var type = new TType();
            _configuration.GetSection(sectionName).Bind(type);
            return type;
        }

        public string GetConfigurationValue(string key)
        {
            return _configuration.GetValue<string>(key);
        }
    }
}