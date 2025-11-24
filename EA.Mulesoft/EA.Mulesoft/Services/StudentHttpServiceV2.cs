using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Factories;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;

namespace EA.Mulesoft.Services
{
    public interface IStudentHttpServiceV2 : IHttpService
    {
        Task<StudentsResponseV2> GetStudentsAsync(StudentRequestOptionsV2 options);

        Task<StudentsResponseV2> GetStudentsFromUrlAsync(string url);

        Task<StudentHousingResponse> GetStudentHousingAsync(StudentHousingRequestOptions options);
        Task<StudentHousingResponse> GetStudentHousingFromUrlAsync(string url);

        Task<StudentImmigrationResponse> GetStudentImmigrationAsync(StudentImigrationRequestOptions options);
        Task<StudentImmigrationResponse> GetStudentImmigrationFromUrlAsync(string url);
    }

    public class StudentHttpServiceV2 : BaseHttpService, IStudentHttpServiceV2
    {
        private readonly IStudentRequestFactoryV2 _requestFactory;

        public StudentHttpServiceV2(IStudentRequestFactoryV2 requestFactory,
            IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        public async Task<StudentsResponseV2> GetStudentsAsync(StudentRequestOptionsV2 options)
        {
            var request = _requestFactory.CreateGetStudentsRequest(options);
            LogInformation($"StudentHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<StudentsResponseV2>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<StudentsResponseV2> GetStudentsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"StudentHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<StudentsResponseV2>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<StudentHousingResponse> GetStudentHousingAsync(StudentHousingRequestOptions options)
        {
            var request = _requestFactory.CreateGetStudentsHousingRequest(options);
            LogInformation($"StudentHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<StudentHousingResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<StudentHousingResponse> GetStudentHousingFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"StudentHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<StudentHousingResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<StudentImmigrationResponse> GetStudentImmigrationAsync(StudentImigrationRequestOptions options)
        {
            var request = _requestFactory.CreateGetStudentImmigrationRequest(options);
            LogInformation($"StudentHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<StudentImmigrationResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<StudentImmigrationResponse> GetStudentImmigrationFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"StudentHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<StudentImmigrationResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }
    }
}
