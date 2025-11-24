using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Factories;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;

namespace EA.Mulesoft.Services
{
    public interface IAcademicCoursesHttpService : IHttpService
    {
        Task<AcademicCoursesResponse> GetCoursesAsync(AcademicCoursesRequestOptions options);

        Task<AcademicCoursesResponse> GetCoursesFromUrlAsync(string url);
    }

    public class AcademicCoursesHttpService : BaseHttpService, IAcademicCoursesHttpService
    {
        private readonly IAcademicCoursesRequestFactory _requestFactory;

        public AcademicCoursesHttpService(IAcademicCoursesRequestFactory requestFactory,
            IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        public async Task<AcademicCoursesResponse> GetCoursesAsync(AcademicCoursesRequestOptions options)
        {
            var request = _requestFactory.CreateGetCourseRequest(options);
            LogInformation($"CoursesHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicCoursesResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<AcademicCoursesResponse> GetCoursesFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"CoursesHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<AcademicCoursesResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }
    }
}
