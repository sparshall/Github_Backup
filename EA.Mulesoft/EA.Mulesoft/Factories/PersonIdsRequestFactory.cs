using System.Net.Http;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Factories
{
    public interface IPersonIdsRequestFactory
    {
        HttpRequestMessage CreateGetPersonIdRequest(string personId, PersonIdType idType);
        
        HttpRequestMessage CreateGetPersonIdsRequest(PersonIdRequestOptions options);
        
        HttpRequestMessage CreateRequest(HttpMethod method, string url);
    }

    public class PersonIdsRequestFactory : BaseRequestFactory, IPersonIdsRequestFactory
    {
        public const string ENDPOINT_NAME = "Person";

        private readonly IPersonIdQueryStringHelper _queryStringHelper;

        public PersonIdsRequestFactory(IPersonIdQueryStringHelper queryStringHelper, ISecretsProvider secretsProvider, IAuthorizationService authorizationService, IMulesoftConfigurationProvider mulesoftConfigurationProvider)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
        }

        public HttpRequestMessage CreateGetPersonIdRequest(string personId, PersonIdType idType)
        {
            var path = $"/{API_VERSION}/person/ids/{personId}?SearchField={idType.GetParameterName()}";

            return CreateRequestForPath(path);
        }

        public HttpRequestMessage CreateGetPersonIdsRequest(PersonIdRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/person/ids";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }
    }
}
