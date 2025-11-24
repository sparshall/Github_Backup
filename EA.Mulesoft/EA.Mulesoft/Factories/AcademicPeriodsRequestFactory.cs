using System.Net.Http;
using System.Runtime.CompilerServices;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Factories
{
    public interface IAcademicPeriodsRequestFactory
    {
        HttpRequestMessage CreateGetPeriodRequest(AcademicPeriodsRequestOptions options);
        HttpRequestMessage CreateRequest(HttpMethod method, string url);
        HttpRequestMessage CreateGetPeriodDetailRequest(AcademicPeriodDetailsRequestOptions options);
    }

    public class AcademicPeriodsRequestFactory : BaseRequestFactory, IAcademicPeriodsRequestFactory
    {
        public const string ENDPOINT_NAME = "Periods";


        private readonly IAcademicPeriodsQueryStringHelper _queryStringHelper;

        public AcademicPeriodsRequestFactory(IAcademicPeriodsQueryStringHelper queryStringHelper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
        }

        public HttpRequestMessage CreateGetPeriodRequest(AcademicPeriodsRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/academic/academicPeriods";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }

        public HttpRequestMessage CreateGetPeriodDetailRequest(AcademicPeriodDetailsRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/academic/academicPeriods/details";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }
    }
}
