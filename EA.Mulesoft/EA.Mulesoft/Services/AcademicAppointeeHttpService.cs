using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Factories;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;

namespace EA.Mulesoft.Services
{
    public interface IAcademicAppointeeHttpService : IHttpService
    {
        Task<AcademicAppointeesResponse> GetAcademicAppointeesAsync(AcademicAppointeeRequestOptions options);

        Task<AcademicAppointeesResponse> GetAcademicAppointeesFromUrlAsync(string url);
    }

    public class AcademicAppointeeHttpService : BaseHttpService, IAcademicAppointeeHttpService
    {
        private readonly IAcademicAppointeeRequestFactory _requestFactory;

        public AcademicAppointeeHttpService(IAcademicAppointeeRequestFactory requestFactory,
            IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        public async Task<AcademicAppointeesResponse> GetAcademicAppointeesAsync(AcademicAppointeeRequestOptions options)
        {
            var request = _requestFactory.CreateGetAcademicAppointeesRequest(options);
            LogInformation($"{nameof(AcademicAppointeeHttpService)} using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicAppointeesResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AcademicAppointeesResponse> GetAcademicAppointeesFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"{nameof(AcademicAppointeeHttpService)} using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicAppointeesResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }
    }
}
