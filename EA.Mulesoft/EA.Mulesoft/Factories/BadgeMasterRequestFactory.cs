using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Factories
{
    public interface IBadgeMasterRequestFactory
    {
        HttpRequestMessage CreateGetBadgeMasterRequest(BadgeMasterRequestOptions options);
        HttpRequestMessage CreateRequest(HttpMethod method, string url);
    }
    public class BadgeMasterRequestFactory : BaseRequestFactory, IBadgeMasterRequestFactory
    {
        private readonly IBadgeMasterQueryStringHelper _queryStringHelper;

        public BadgeMasterRequestFactory(ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            IBadgeMasterQueryStringHelper queryStringHelper)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
        }

        public HttpRequestMessage CreateGetBadgeMasterRequest(BadgeMasterRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/person/badgemaster";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }
    
    }
}
