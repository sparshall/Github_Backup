using System.Net.Http;
using System.Runtime.CompilerServices;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Factories
{
    public interface IStudentRequestFactoryV2
    {
        HttpRequestMessage CreateGetStudentsRequest(StudentRequestOptionsV2 options);
        HttpRequestMessage CreateRequest(HttpMethod method, string url);

        HttpRequestMessage CreateGetStudentsHousingRequest(StudentHousingRequestOptions options);
        HttpRequestMessage CreateGetStudentImmigrationRequest(StudentImigrationRequestOptions options);
    }

    public class StudentRequestFactoryV2 : BaseRequestFactory, IStudentRequestFactoryV2
    {
        public const string ENDPOINT_NAME = "Students";
        

        private readonly IStudentQueryStringHelperV2 _queryStringHelper;

        public StudentRequestFactoryV2(IStudentQueryStringHelperV2 queryStringHelper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
            this.API_VERSION = "v2";
        }

        public HttpRequestMessage CreateGetStudentsRequest(StudentRequestOptionsV2 options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/person/students";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }

        public HttpRequestMessage CreateGetStudentsHousingRequest(StudentHousingRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/person/students/housing";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }

        public HttpRequestMessage CreateGetStudentImmigrationRequest(StudentImigrationRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/person/students/immigrationDetails";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }
    }
}
