using System.Net.Http;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Factories
{
    public interface IStudentRequestFactory
    {
        HttpRequestMessage CreateGetStudentsRequest(StudentRequestOptions options);
        HttpRequestMessage CreateRequest(HttpMethod method, string url);
    }

    public class StudentRequestFactory : BaseRequestFactory, IStudentRequestFactory
    {
        public const string ENDPOINT_NAME = "Students";

        private readonly IStudentQueryStringHelper _queryStringHelper;

        public StudentRequestFactory(IStudentQueryStringHelper queryStringHelper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
        }

        public HttpRequestMessage CreateGetStudentsRequest(StudentRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/person/students";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }
    }
}
