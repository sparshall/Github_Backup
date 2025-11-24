using System.Net.Http;
using EA.KeyVault;
using EA.Maximo.Configuration;
using IdentityModel.Client;

namespace EA.Maximo.Factories
{
    public interface ISystemInfoRequestFactory
    {
        HttpRequestMessage CreateRequestForSystemInfo();

        HttpRequestMessage CreateRequestForWhoAmI();
    }

    public class SystemInfoRequestFactory : BaseRequestFactory, ISystemInfoRequestFactory
    {
        public SystemInfoRequestFactory(ISecretsProvider secretsProvider, MaximoSettings settings)
            : base(secretsProvider, settings)
        {
        }

        public HttpRequestMessage CreateRequestForSystemInfo()
        {
            return CreateRequestForPath("/systeminfo");
        }

        public HttpRequestMessage CreateRequestForWhoAmI()
        {
            return CreateRequestForPath("/whoami");
        }
    }
}
