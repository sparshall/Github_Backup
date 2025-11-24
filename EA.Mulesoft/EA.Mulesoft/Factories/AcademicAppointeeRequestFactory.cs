using System.Net.Http;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Factories
{
    public interface IAcademicAppointeeRequestFactory
    {
        HttpRequestMessage CreateGetAcademicAppointeesRequest(AcademicAppointeeRequestOptions options);

        HttpRequestMessage CreateRequest(HttpMethod method, string url);
    }

    public class AcademicAppointeeRequestFactory : BaseRequestFactory, IAcademicAppointeeRequestFactory
    {
        public const string ENDPOINT_NAME = "AcademicAppointee";

        private readonly IAcademicAppointeeQueryStringHelper _queryStringHelper;

        public AcademicAppointeeRequestFactory(IAcademicAppointeeQueryStringHelper queryStringHelper,
            ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
        }

        /// <summary>
        /// Defines the endpoint URL/path for the AcademicAppointee request
        /// </summary>
        /// <returns></returns>
        public HttpRequestMessage CreateGetAcademicAppointeesRequest(AcademicAppointeeRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/person/appointees";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }
    }
}
