using System.Net.Http;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Factories
{
    public interface IOrganizationRequestFactory
    {
        HttpRequestMessage CreateGetCostCenterHierarchyRequest(CostCenterHierarchyRequestOptions options);

        HttpRequestMessage CreateCostCenterByIdRequest(string id, bool includeHierarchyData);

        HttpRequestMessage CreateCostCentersRequest(CostCentersRequestOptions options);

        HttpRequestMessage CreateCostCenterWorktagRequest(string worktagId);

        HttpRequestMessage CreateCostCenterWorktagsRequest(CostCenterWorktagsRequestOptions options);

        HttpRequestMessage CreateOrganizationIdRequest(string organizationId, bool includeHierarchy);

        HttpRequestMessage CreateOrganizationsRequest(OrganizationRequestOptions options);

        HttpRequestMessage CreateRequest(HttpMethod method, string url);
    }

    public class OrganizationRequestFactory : BaseRequestFactory, IOrganizationRequestFactory
    {
        public const string ENDPOINT_NAME = "Organization";

        private readonly IOrganizationQueryStringHelper _queryStringHelper;

        public OrganizationRequestFactory(ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            IOrganizationQueryStringHelper queryStringHelper)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
        }

        public HttpRequestMessage CreateGetCostCenterHierarchyRequest(CostCenterHierarchyRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/organization/hierarchies";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }

        public HttpRequestMessage CreateCostCenterByIdRequest(string id, bool includeHierarchyData)
        {
            var path = $"/{API_VERSION}/organization/costcenters/{id}{QUERY_STRING_SEPARATOR}Include_Hierarchy_Data={includeHierarchyData.ToLower()}";

            return CreateRequestForPath(path);
        }

        public HttpRequestMessage CreateCostCentersRequest(CostCentersRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/organization/costcenters";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }

        public HttpRequestMessage CreateCostCenterWorktagRequest(string worktagId)
        {
            var path = $"/{API_VERSION}/organization/costcenters/worktags/{worktagId}";

            return CreateRequestForPath(path);
        }

        public HttpRequestMessage CreateCostCenterWorktagsRequest(CostCenterWorktagsRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/organization/costcenters/worktags";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }

        public HttpRequestMessage CreateOrganizationIdRequest(string organizationId, bool includeHierarchy)
        {
            var path = $"/{API_VERSION}/organization/organizations/{organizationId}{QUERY_STRING_SEPARATOR}Include_Hierarchy_Data={includeHierarchy.ToLower()}";

            return CreateRequestForPath(path);
        }

        public HttpRequestMessage CreateOrganizationsRequest(OrganizationRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/organization/organizations";
            if (options.UseBulkEndPoint)
            {
                path = $"{path}/bulk";
            }

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }
    }
}
