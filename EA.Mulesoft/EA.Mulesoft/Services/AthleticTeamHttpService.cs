using EA.Mulesoft.Configuration;
using EA.Mulesoft.Factories;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;

namespace EA.Mulesoft.Services
{
    public interface IAthleticTeamHttpService : IHttpService
    {
        Task<AthleticTeamsResponse> GetAthleticTeamsAsync();
        Task<AthleticTeamsResponse> GetAthleticTeamsAsync(AthleticTeamsRequestOptions options);
        Task<AthleticTeamsResponse> GetAthleticTeamsFromUrlAsync(string url);

        Task<AthleticTeamMembershipsResponse> GetAthleticTeamMembershipsAsync();
        Task<AthleticTeamMembershipsResponse> GetAthleticTeamMembershipsAsync(AthleticTeamMembershipRequestOptions options);
        Task<AthleticTeamMembershipsResponse> GetAthleticTeamMembershipsFromUrlAsync(string url);
    }
    public class AthleticTeamHttpService : BaseHttpService, IAthleticTeamHttpService
    {
        private readonly IAthleticTeamRequestFactory _requestFactory;

        public AthleticTeamHttpService(IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            IAthleticTeamRequestFactory requestFactory,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        public async Task<AthleticTeamsResponse> GetAthleticTeamsAsync()
        {
            var request = _requestFactory.CreateGetAthleticTeamsRequest();
            LogInformation($"AcademicHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AthleticTeamsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AthleticTeamsResponse> GetAthleticTeamsAsync(AthleticTeamsRequestOptions options)
        {
            var request = _requestFactory.CreateGetAthleticTeamsRequest(options);
            LogInformation($"AcademicHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AthleticTeamsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AthleticTeamsResponse> GetAthleticTeamsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"OrganizationHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AthleticTeamsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AthleticTeamMembershipsResponse> GetAthleticTeamMembershipsAsync()
        {
            var request = _requestFactory.CreateGetAthleticTeamMembershipsRequest();
            LogInformation($"AcademicHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AthleticTeamMembershipsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AthleticTeamMembershipsResponse> GetAthleticTeamMembershipsAsync(AthleticTeamMembershipRequestOptions options)
        {
            var request = _requestFactory.CreateGetAthleticTeamMembershipsRequest(options);
            LogInformation($"AcademicHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AthleticTeamMembershipsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AthleticTeamMembershipsResponse> GetAthleticTeamMembershipsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"OrganizationHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AthleticTeamMembershipsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }
    }
}
