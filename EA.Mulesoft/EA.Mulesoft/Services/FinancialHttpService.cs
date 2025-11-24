using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Factories;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Financial;

namespace EA.Mulesoft.Services
{
    public interface IFinancialHttpService : IHttpService
    {
        Task<JournalResponse> GetAllJournalsAsync(JournalRequestOptions options);

        Task<ISPResponse> GetAllISPsAsync(ISPRequestOptions options);

        Task<ISPResponse> GetISPsFromUrlAsync(string url);

        Task<GiftsResponse> GetGiftsAsync(GiftsRequestOptions options);

        Task<GiftsResponse> GetGiftsFromUrlAsync(string url);

        Task<IsdOutboundResponse> GetIsdOutboundAsync(IsdOutboundRequestOptions options);

        Task<IsdOutboundResponse> GetIsdOutboundFromUrlAsync(string url);

        Task<JournalResponse> GetJournalsFromUrlAsync(string url);

        Task<IsdInboundResponse> PostIsdInboundAsync(InternalServiceDeliveryInbound value);
        Task<GrantsResponse> GetGrantsAsync(GrantRequestOptions options);
        Task<GrantsResponse> GetGrantsFromUrlAsync(string url);
        Task<ProjectsResponse> GetProjectsAsync(ProjectRequestOptions options);
        Task<ProjectsResponse> GetProjectsFromUrlAsync(string url);
    }

    public class FinancialHttpService : BaseHttpService, IFinancialHttpService
    {
        private readonly IFinancialRequestFactory _requestFactory;

        public FinancialHttpService(IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            IFinancialRequestFactory requestFactory,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        public async Task<JournalResponse> GetAllJournalsAsync(JournalRequestOptions options)
        {
            var request = _requestFactory.CreateGetJournalsRequest(options);
            LogInformation($"FinancialHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<JournalResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<ISPResponse> GetAllISPsAsync(ISPRequestOptions options) 
        {
            var request = _requestFactory.CreateISPsRequest(options);

            LogInformation($"FinancialHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<ISPResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<ISPResponse> GetISPsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"FinancialHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<ISPResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<GiftsResponse> GetGiftsAsync(GiftsRequestOptions options)
        {
            var request = _requestFactory.CreateGiftsRequest(options);
            LogInformation($"FinancialHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<GiftsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<GiftsResponse> GetGiftsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"FinancialHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<GiftsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<IsdOutboundResponse> GetIsdOutboundAsync(IsdOutboundRequestOptions options)
        {
            var request = _requestFactory.CreateIsdOutboundRequest(options);
            LogInformation($"FinancialHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<IsdOutboundResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<IsdOutboundResponse> GetIsdOutboundFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"FinancialHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<IsdOutboundResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<JournalResponse> GetJournalsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"FinancialHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<JournalResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<IsdInboundResponse> PostIsdInboundAsync(InternalServiceDeliveryInbound value)
        {
            var request = _requestFactory.CreateIsdInboundRequest(value);
            LogInformation($"FinancialHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<IsdInboundResponse>(request);

            return response;
        }

        public async Task<GrantsResponse> GetGrantsAsync(GrantRequestOptions options)
        {
            var request = _requestFactory.CreateGrantsRequest(options);
            LogInformation($"FinancialHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<GrantsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<GrantsResponse> GetGrantsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"FinancialHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<GrantsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<ProjectsResponse> GetProjectsAsync(ProjectRequestOptions options)
        {
            var request = _requestFactory.CreateProjectsRequest(options);
            LogInformation($"FinancialHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<ProjectsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<ProjectsResponse> GetProjectsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"FinancialHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<ProjectsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }
    }
}
