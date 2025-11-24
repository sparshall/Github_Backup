using System.Net.Http;
using EA.KeyVault;
using EA.Mulesoft.Configuration;

namespace EA.Mulesoft
{
    public interface IAcademicAffiliateRequestFactory
    {
        HttpRequestMessage CreateGetAcademicAffiliatesRequest();
    }

    /// <summary>
    /// Factory for creating API requests and URI/paths for Academic Affiliates
    /// </summary>
    public class AcademicAffiliateRequestFactory : BaseRequestFactory, IAcademicAffiliateRequestFactory
    {
        public const string ENDPOINT_NAME = "AcademicAffiliate";

        public AcademicAffiliateRequestFactory(IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
        }

        /// <summary>
        /// Defines the endpoint URL/path for the AcademicAffiliate request
        /// </summary>
        /// <returns></returns>
        public HttpRequestMessage CreateGetAcademicAffiliatesRequest()
        {
            var path = $"/{API_VERSION}/person/academicaffiliates";

            return CreateRequestForPath(path);
        }
    }
}