using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Factories;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;

namespace EA.Mulesoft.Services
{
    public interface IPersonHttpService
    {
        Task<PersonIdsResponse> GetAllPersonIdsAsync(PersonIdRequestOptions options);
        Task<PersonId> GetPersonIdAsync(string personId, PersonIdType idType);
        Task<PersonIdsResponse> GetPersonIdsFromUrlAsync(string url);
    }

    public class PersonHttpService : BaseHttpService, IPersonHttpService
    {
        private readonly IPersonIdsRequestFactory _requestFactory;

        public PersonHttpService(IPersonIdsRequestFactory requestFactory,
            IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        public async Task<PersonIdsResponse> GetAllPersonIdsAsync(PersonIdRequestOptions options)
        {
            var request = _requestFactory.CreateGetPersonIdsRequest(options);
            LogInformation($"PersonHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<PersonIdsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<PersonId> GetPersonIdAsync(string personId, PersonIdType idType)
        {
            var request = _requestFactory.CreateGetPersonIdRequest(personId, idType);
            LogInformation($"PersonHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<PersonIdsResponse>(request);

            return response?.Data?.FirstOrDefault() ?? null;
        }

        public async Task<PersonIdsResponse> GetPersonIdsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"PersonHttpService using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<PersonIdsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }
    }
}
