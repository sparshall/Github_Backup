using System.Net.Http;
using System.Runtime.CompilerServices;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Factories
{
    public interface IAcademicSectionsRequestFactory
    {
        HttpRequestMessage CreateGetSectionRequest(AcademicSectionsRequestOptions options);
        HttpRequestMessage CreateRequest(HttpMethod method, string url);
    }

    public class AcademicSectionsRequestFactory : BaseRequestFactory, IAcademicSectionsRequestFactory
    {
        public const string ENDPOINT_NAME = "Sections";
        

        private readonly IAcademicSectionsQueryStringHelper _queryStringHelper;

        public AcademicSectionsRequestFactory(IAcademicSectionsQueryStringHelper queryStringHelper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
        }

        public HttpRequestMessage CreateGetSectionRequest(AcademicSectionsRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/academic/sections";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }
    }
}
