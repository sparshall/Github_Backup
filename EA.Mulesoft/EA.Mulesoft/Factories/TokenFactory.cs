using System;
using System.Threading.Tasks;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using IdentityModel.Client;
using Microsoft.Extensions.Caching.Memory;

namespace EA.Mulesoft
{
    public interface ITokenFactory
    {
        Task<TokenResponse> FetchToken(ICacheEntry entry);
    }

    public class TokenFactory : ITokenFactory
    {
        private readonly IMulesoftConfigurationProvider _configurationProvider;
        private readonly ISecretsProvider _secretsProvider;
        private readonly IHttpClientWrapper _httpClientWrapper;

        public TokenFactory(IHttpClientWrapper httpClientWrapper,
            IMulesoftConfigurationProvider configurationProvider,
            ISecretsProvider secretsProvider)
        {
            _configurationProvider = configurationProvider;
            _secretsProvider = secretsProvider;
            _httpClientWrapper = httpClientWrapper;
        }

        public async Task<TokenResponse> FetchToken(ICacheEntry entry)
        {
            var token = await RequestClientCredentialsTokenAsync(entry, _configurationProvider.GetConfiguredMulesoftOptions());
            await Task.Delay(_configurationProvider.GetConfiguredMulesoftOptions().TokenDelay);
            return token;
        }

        private async Task<TokenResponse> RequestClientCredentialsTokenAsync(ICacheEntry entry, MulesoftOptions configOptions)
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(180);

            var authority = await _secretsProvider.GetSecretAsync(configOptions.Authorization.AuthorityKey);
            var clientId = await _secretsProvider.GetSecretAsync(configOptions.Authorization.ClientIdKey);
            var clientSecret = await _secretsProvider.GetSecretAsync(configOptions.Authorization.SecretKey);

            return await _httpClientWrapper.RequestClientCredentialsTokenAsync(new ClientCredentialsTokenRequest
            {
                Address = $"{authority.AppendIfNotExists("/")}connect/token",
                ClientId = clientId,
                ClientSecret = clientSecret
            });
        }
    }
}
