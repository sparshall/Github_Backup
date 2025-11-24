using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Factories;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;

namespace EA.Mulesoft.Services
{
    public interface IOrganizationHttpService : IHttpService
    {
        Task<OrganizationResponse> GetCostCenterByIdAsync(string id, bool includeHierarchyData);

        Task<CostCenterHierarchyResponse> GetCostCenterHierarchyAsync(CostCenterHierarchyRequestOptions options);

        Task<OrganizationsResponse> GetCostCentersAsync(CostCentersRequestOptions options);

        Task<OrganizationsResponse> GetCostCentersFromUrlAsync(string url);

        Task<CostCenterWorktagResponse> GetCostCenterWorktagAsync(string worktagId);

        Task<CostCenterWorktagsResponse> GetCostCenterWorktagsAsync(CostCenterWorktagsRequestOptions options);

        Task<CostCenterWorktagsResponse> GetCostCenterWorktagsFromUrlAsync(string url);

        Task<OrganizationResponse> GetOrganizationByIdAsync(string organizationId, bool includeHierarchy);

        Task<OrganizationsResponse> GetOrganizationsAsync(OrganizationRequestOptions options);

        Task<OrganizationsResponse> GetOrganizationsFromUrlAsync(string url);
    }

    public class OrganizationHttpService : BaseHttpService, IOrganizationHttpService
    {
        private readonly IOrganizationRequestFactory _requestFactory;

        public OrganizationHttpService(IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            IOrganizationRequestFactory requestFactory,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        public async Task<OrganizationResponse> GetCostCenterByIdAsync(string id, bool includeHierarchyData)
        {
            var request = _requestFactory.CreateCostCenterByIdRequest(id, includeHierarchyData);
            return await CallEndpointWithRequest<OrganizationResponse>(request);
        }

        public async Task<CostCenterHierarchyResponse> GetCostCenterHierarchyAsync(CostCenterHierarchyRequestOptions options)
        {
            var request = _requestFactory.CreateGetCostCenterHierarchyRequest(options);
            return await CallEndpointWithRequest<CostCenterHierarchyResponse>(request);
        }

        public async Task<OrganizationsResponse> GetCostCentersAsync(CostCentersRequestOptions options)
        {
            var request = _requestFactory.CreateCostCentersRequest(options);
            LogInformation($"OrganizationHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<OrganizationsResponse>(request);
            response.Data = response.Data?.Where(d => d != null).ToList();

            return response;
        }

        public async Task<OrganizationsResponse> GetCostCentersFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"OrganizationHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<OrganizationsResponse>(request);
            response.Data = response.Data?.Where(d => d != null).ToList();

            return response;
        }

        public async Task<CostCenterWorktagResponse> GetCostCenterWorktagAsync(string worktagId)
        {
            var request = _requestFactory.CreateCostCenterWorktagRequest(worktagId);
            return await CallEndpointWithRequest<CostCenterWorktagResponse>(request);
        }

        public async Task<CostCenterWorktagsResponse> GetCostCenterWorktagsAsync(CostCenterWorktagsRequestOptions options)
        {
            var request = _requestFactory.CreateCostCenterWorktagsRequest(options);

            var response = await CallEndpointWithRequest<CostCenterWorktagsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<CostCenterWorktagsResponse> GetCostCenterWorktagsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"OrganizationHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<CostCenterWorktagsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<OrganizationResponse> GetOrganizationByIdAsync(string organizationId, bool includeHierarchy)
        {
            var request = _requestFactory.CreateOrganizationIdRequest(organizationId, includeHierarchy);
            LogInformation($"OrganizationHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<OrganizationResponse>(request);

            return response;
        }

        public async Task<OrganizationsResponse> GetOrganizationsAsync(OrganizationRequestOptions options)
        {
            var request = _requestFactory.CreateOrganizationsRequest(options);
            LogInformation($"OrganizationHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<OrganizationsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<OrganizationsResponse> GetOrganizationsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"OrganizationHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<OrganizationsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }
    }
}
