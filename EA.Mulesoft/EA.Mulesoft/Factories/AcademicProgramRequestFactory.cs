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
    public interface IAcademicProgramRequestFactory
    {
        HttpRequestMessage CreateGetAcademicProgramsRequest();
        HttpRequestMessage CreateGetAcademicProgramsRequest(AcademicProgramRequestOptions options);

        HttpRequestMessage CreateGetAcademicProgramDetailsRequest(AcademicProgramDetailRequestOptions options);

        HttpRequestMessage CreateRequest(HttpMethod method, string url);
    }
    public class AcademicProgramRequestFactory : BaseRequestFactory, IAcademicProgramRequestFactory
    {
        private readonly IAcademicProgramQueryStringHelper _queryStringHelper;

        public AcademicProgramRequestFactory(IAcademicProgramQueryStringHelper queryStringHelper,
            ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
        }

        public HttpRequestMessage CreateGetAcademicProgramsRequest()
        {
            var path = $"/{API_VERSION}/academic/programs";

            return CreateRequestForPath(path);
        }

        public HttpRequestMessage CreateGetAcademicProgramsRequest(AcademicProgramRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/academic/programs";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }

        public HttpRequestMessage CreateGetAcademicProgramDetailsRequest(AcademicProgramDetailRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/academic/programs/details";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }
    }
}
