using EA.Mulesoft.Configuration;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EA.Mulesoft.Factories;
using System.Net.Http;

namespace EA.Mulesoft.Services
{
    public interface IAcademicProgramHttpService : IHttpService
    {
        Task<AcademicProgramsResponse> GetAcademicProgramsAsync();
        Task<AcademicProgramsResponse> GetAcademicProgramsAsync(AcademicProgramRequestOptions options);
        Task<AcademicProgramsResponse> GetAcademicProgramsFromUrlAsync(string url);

        Task<AcademicProgramDetailsResponse> GetAcademicProgramDetailsAsync(AcademicProgramDetailRequestOptions options);
        Task<AcademicProgramDetailsResponse> GetAcademicProgramDetailsFromUrlAsync(string url);
    }

    public class AcademicProgramHttpService : BaseHttpService, IAcademicProgramHttpService
    {
        private readonly IAcademicProgramRequestFactory _requestFactory;

        public AcademicProgramHttpService(IAcademicProgramRequestFactory requestFactory,
            IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        public async Task<AcademicProgramsResponse> GetAcademicProgramsAsync()
        {
            var request = _requestFactory.CreateGetAcademicProgramsRequest();
            LogInformation($"AcademicHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicProgramsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AcademicProgramsResponse> GetAcademicProgramsAsync(AcademicProgramRequestOptions options)
        {
            var request = _requestFactory.CreateGetAcademicProgramsRequest(options);
            LogInformation($"AcademicHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicProgramsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AcademicProgramsResponse> GetAcademicProgramsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"OrganizationHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicProgramsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AcademicProgramDetailsResponse> GetAcademicProgramDetailsAsync(AcademicProgramDetailRequestOptions options)
        {
            var request = _requestFactory.CreateGetAcademicProgramDetailsRequest(options);
            LogInformation($"AcademicHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicProgramDetailsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AcademicProgramDetailsResponse> GetAcademicProgramDetailsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"OrganizationHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicProgramDetailsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }
    }
}
