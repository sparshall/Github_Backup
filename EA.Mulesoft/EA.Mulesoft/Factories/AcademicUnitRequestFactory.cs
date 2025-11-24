using System.Net.Http;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Factories
{
    public interface IAcademicUnitRequestFactory
    {
        HttpRequestMessage CreateGetAcademicUnitsRequest(AcademicUnitRequestOptions options);
        HttpRequestMessage CreateRequest(HttpMethod method, string url);
    }

    public class AcademicUnitRequestFactory : BaseRequestFactory, IAcademicUnitRequestFactory
    {
        public const string ENDPOINT_NAME = "AcademicUnit";

        private readonly IAcademicUnitQueryStringHelper _queryStringHelper;

        public AcademicUnitRequestFactory(IAcademicUnitQueryStringHelper queryStringHelper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
        }

        public HttpRequestMessage CreateGetAcademicUnitsRequest(AcademicUnitRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/organization/academicunits";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }
    }
}
