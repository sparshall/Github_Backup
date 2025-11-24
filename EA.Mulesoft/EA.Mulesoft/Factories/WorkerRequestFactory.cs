using System.Net.Http;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;

namespace EA.Mulesoft
{
    public interface IWorkerRequestFactory
    {
        HttpRequestMessage CreateGetWorkerIdsRequest(WorkerIdsRequestOptions options);

        HttpRequestMessage CreateGetWorkersRequest(WorkerRequestOptions options, int listSkip = 0, int listTake = 0);

        HttpRequestMessage CreateRequest(HttpMethod method, string url);
    }

    public class WorkerRequestFactory : BaseRequestFactory, IWorkerRequestFactory
    {
        public const string ENDPOINT_NAME = "Worker";

        private readonly IWorkerQueryStringHelper _queryStringHelper;

        public WorkerRequestFactory(IWorkerQueryStringHelper queryStringHelper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
        }

        public HttpRequestMessage CreateGetWorkerIdsRequest(WorkerIdsRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/person/workers/ids";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }

        public HttpRequestMessage CreateGetWorkersRequest(WorkerRequestOptions options, int listSkip = 0, int listTake = 0)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options, listSkip, listTake);

            var path = $"/{API_VERSION}/person/workers";

            if (options.UseBulkEndPoint)
            {
                path += "/bulk";
            }

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }
    }
}
