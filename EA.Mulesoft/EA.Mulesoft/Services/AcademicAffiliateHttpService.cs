using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Models.Domain;

namespace EA.Mulesoft
{
    public interface IAcademicAffiliateHttpService : IHttpService
    {
        Task<AcademicAffiliatesResponse> GetAllAcademicAffiliatesAsync();
    }

    public class AcademicAffiliateHttpService : BaseHttpService, IAcademicAffiliateHttpService
    {
        private readonly IAcademicAffiliateRequestFactory _requestFactory;

        public AcademicAffiliateHttpService(IAcademicAffiliateRequestFactory requestFactory,
            IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        /// <summary>
        /// Calls the {api_version}/person/academicaffiliates endpoint
        /// </summary>
        /// <param name="options"></param>
        /// <returns></returns>
        public async Task<AcademicAffiliatesResponse> GetAllAcademicAffiliatesAsync()
        {
            var request = _requestFactory.CreateGetAcademicAffiliatesRequest();

            var response = await CallEndpointWithRequest<AcademicAffiliatesResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }
    }
}
