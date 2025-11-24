using EA.Mulesoft.Configuration;
using EA.Mulesoft.Factories;
using EA.Mulesoft.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Services
{
    public interface IBadgeMasterHttpService
    {
        Task<BadgeMasterResponse> GetBadgeMasterAsync(BadgeMasterRequestOptions options);
        Task<BadgeMasterResponse> GetBadgeMasterFromUrlAsync(string url);
    }
    public class BadgeMasterHttpService : BaseHttpService, IBadgeMasterHttpService
    {
        private readonly IBadgeMasterRequestFactory _requestFactory;
        public BadgeMasterHttpService(IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            IBadgeMasterRequestFactory requestFactory,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        public async Task<BadgeMasterResponse> GetBadgeMasterAsync(BadgeMasterRequestOptions options)
        {
            var request = _requestFactory.CreateGetBadgeMasterRequest(options);
            LogInformation($"BadgeMasterHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<BadgeMasterResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<BadgeMasterResponse> GetBadgeMasterFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"BadgeMasterHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<BadgeMasterResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }
    }
}
