using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Factories;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;

namespace EA.Mulesoft.Services
{
    public interface IAcademicUnitHttpService : IHttpService
    {
        Task<AcademicUnitsResponse> GetAllAcademicUnitsAsync(AcademicUnitRequestOptions options);
        Task<AcademicUnitsResponse> GetAcademicUnitsFromUrlAsync(string url);
    }

    public class AcademicUnitHttpService : BaseHttpService, IAcademicUnitHttpService
    {
        private readonly IAcademicUnitRequestFactory _requestFactory;

        public AcademicUnitHttpService(IAcademicUnitRequestFactory requestFactory,
            IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        public async Task<AcademicUnitsResponse> GetAcademicUnitsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"AcademicUnitHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicUnitsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AcademicUnitsResponse> GetAllAcademicUnitsAsync(AcademicUnitRequestOptions options)
        {
            var request = _requestFactory.CreateGetAcademicUnitsRequest(options);
            LogInformation($"AcademicUnitHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicUnitsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }
    }
}
