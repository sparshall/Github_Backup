using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Factories;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;

namespace EA.Mulesoft.Services
{
    public interface IStudentHttpService : IHttpService
    {
        Task<StudentsResponse> GetStudentsAsync(StudentRequestOptions options);

        Task<StudentsResponse> GetStudentsFromUrlAsync(string url);
    }

    public class StudentHttpService : BaseHttpService, IStudentHttpService
    {
        private readonly IStudentRequestFactory _requestFactory;

        public StudentHttpService(IStudentRequestFactory requestFactory,
            IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        public async Task<StudentsResponse> GetStudentsAsync(StudentRequestOptions options)
        {
            var request = _requestFactory.CreateGetStudentsRequest(options);
            LogInformation($"StudentHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<StudentsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<StudentsResponse> GetStudentsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"StudentHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<StudentsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }
    }
}
