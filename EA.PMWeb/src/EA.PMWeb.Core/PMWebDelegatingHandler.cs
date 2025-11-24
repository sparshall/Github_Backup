using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using EA.KeyVault;

namespace EA.PMWeb.Core
{
    public class PMWebDelegatingHandler : DelegatingHandler
    {
        private readonly IOptionsProvider _optionsProvider;
        private readonly ISecretsProvider _secretsProvider;

        public PMWebDelegatingHandler(IOptionsProvider provider, ISecretsProvider secretsProvider)
        {
            _optionsProvider = provider;
            _secretsProvider = secretsProvider;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var options = _optionsProvider.GetConfiguredOptions();
            request.Headers.Add("APIKey", await _secretsProvider.GetSecretAsync(options.ApiVaultKey));
            request.Headers.Add("PMWebAuth", await _secretsProvider.GetSecretAsync(options.PMWebAuthKey));

            return await base.SendAsync(request, cancellationToken);
        }
    }
}