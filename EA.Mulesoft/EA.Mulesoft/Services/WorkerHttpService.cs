using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;

namespace EA.Mulesoft
{
    public interface IWorkerHttpService : IHttpService
    {
        Task<WorkerIdsResponse> GetAllWorkerIdsAsync(WorkerIdsRequestOptions options);

        Task<WorkersResponse> GetAllWorkersAsync(WorkerRequestOptions options, int listSkip = 0, int listTake = 0);

        Task<WorkerIdsResponse> GetWorkerIdsFromUrlAsync(string url);

        Task<WorkersResponse> GetWorkersFromUrlAsync(string url);
    }

    public class WorkerHttpService : BaseHttpService, IWorkerHttpService
    {
        private readonly IWorkerRequestFactory _requestFactory;

        public WorkerHttpService(IWorkerRequestFactory requestFactory,
            IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        public async Task<WorkerIdsResponse> GetAllWorkerIdsAsync(WorkerIdsRequestOptions options)
        {
            var request = _requestFactory.CreateGetWorkerIdsRequest(options);
            LogInformation($"{nameof(WorkerHttpService)} using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<WorkerIdsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<WorkersResponse> GetAllWorkersAsync(WorkerRequestOptions options, int listSkip = 0, int listTake = 0)
        {
            var request = _requestFactory.CreateGetWorkersRequest(options, listSkip, listTake);
            LogInformation($"{nameof(WorkerHttpService)} using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<WorkersResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<WorkerIdsResponse> GetWorkerIdsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"{nameof(WorkerHttpService)} using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<WorkerIdsResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }

        public async Task<WorkersResponse> GetWorkersFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            LogInformation($"{nameof(WorkerHttpService)} using authorization: {request.Headers.Authorization.Parameter}");

            var response = await CallEndpointWithRequest<WorkersResponse>(request);
            response.Data = response.Data.Where(d => d != null).ToList();

            return response;
        }
    }
}
