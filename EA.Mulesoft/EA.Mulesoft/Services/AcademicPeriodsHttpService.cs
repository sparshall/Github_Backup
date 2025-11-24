using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Factories;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;

namespace EA.Mulesoft.Services
{
    public interface IAcademicPeriodsHttpService : IHttpService
    {
        Task<AcademicPeriodsResponse> GetPeriodsAsync(AcademicPeriodsRequestOptions options);

        Task<AcademicPeriodsResponse> GetPeriodsFromUrlAsync(string url);
        Task<AcademicPeriodDetailsResponse> GetPeriodDetailsAsync(AcademicPeriodDetailsRequestOptions options);
        Task<AcademicPeriodDetailsResponse> GetPeriodDetailsFromUrlAsync(string url);
    }

    public class AcademicPeriodsHttpService : BaseHttpService, IAcademicPeriodsHttpService
    {
        private readonly IAcademicPeriodsRequestFactory _requestFactory;

        public AcademicPeriodsHttpService(IAcademicPeriodsRequestFactory requestFactory,
            IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        public async Task<AcademicPeriodsResponse> GetPeriodsAsync(AcademicPeriodsRequestOptions options)
        {
            var request = _requestFactory.CreateGetPeriodRequest(options);
            LogInformation($"PeriodsHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicPeriodsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AcademicPeriodsResponse> GetPeriodsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"PeriodsHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicPeriodsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AcademicPeriodDetailsResponse> GetPeriodDetailsAsync(AcademicPeriodDetailsRequestOptions options)
        {
            var request = _requestFactory.CreateGetPeriodDetailRequest(options);
            LogInformation($"PeriodsHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicPeriodDetailsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AcademicPeriodDetailsResponse> GetPeriodDetailsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"PeriodsHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicPeriodDetailsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }
    }
}
