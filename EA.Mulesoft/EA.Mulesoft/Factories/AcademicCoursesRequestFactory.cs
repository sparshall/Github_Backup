using System.Net.Http;
using System.Runtime.CompilerServices;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Factories
{
    public interface IAcademicCoursesRequestFactory
    {
        HttpRequestMessage CreateGetCourseRequest(AcademicCoursesRequestOptions options);
        HttpRequestMessage CreateRequest(HttpMethod method, string url);
    }

    public class AcademicCoursesRequestFactory : BaseRequestFactory, IAcademicCoursesRequestFactory
    {
        public const string ENDPOINT_NAME = "Courses";
        

        private readonly IAcademicCoursesQueryStringHelper _queryStringHelper;

        public AcademicCoursesRequestFactory(IAcademicCoursesQueryStringHelper queryStringHelper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
        }

        public HttpRequestMessage CreateGetCourseRequest(AcademicCoursesRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/academic/courses";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }
    }
}
