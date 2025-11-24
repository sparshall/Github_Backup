using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Factories;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;

namespace EA.Mulesoft.Services
{
    public interface IAcademicSectionsHttpService : IHttpService
    {
        Task<AcademicSectionsResponse> GetSectionsAsync(AcademicSectionsRequestOptions options);

        Task<AcademicSectionsResponse> GetSectionsFromUrlAsync(string url);
    }

    public class AcademicSectionsHttpService : BaseHttpService, IAcademicSectionsHttpService
    {
        private readonly IAcademicSectionsRequestFactory _requestFactory;

        public AcademicSectionsHttpService(IAcademicSectionsRequestFactory requestFactory,
            IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        public async Task<AcademicSectionsResponse> GetSectionsAsync(AcademicSectionsRequestOptions options)
        {
            var request = _requestFactory.CreateGetSectionRequest(options);
            LogInformation($"SectionsHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicSectionsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AcademicSectionsResponse> GetSectionsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"SectionsHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicSectionsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }
    }
}
