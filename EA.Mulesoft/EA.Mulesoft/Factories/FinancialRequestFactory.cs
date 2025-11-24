using System.Net.Http;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Helpers;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain.Financial;

namespace EA.Mulesoft.Factories
{
    public interface IFinancialRequestFactory
    {
        HttpRequestMessage CreateGetJournalsRequest(JournalRequestOptions options);

        HttpRequestMessage CreateISPsRequest(ISPRequestOptions options);

        HttpRequestMessage CreateGiftsRequest(GiftsRequestOptions options);

        HttpRequestMessage CreateIsdInboundRequest(InternalServiceDeliveryInbound content);

        HttpRequestMessage CreateIsdOutboundRequest(IsdOutboundRequestOptions options);

        HttpRequestMessage CreateRequest(HttpMethod method, string url);
        HttpRequestMessage CreateGrantsRequest(GrantRequestOptions options);
        HttpRequestMessage CreateProjectsRequest(ProjectRequestOptions options);
    }

    public class FinancialRequestFactory : BaseRequestFactory, IFinancialRequestFactory
    {
        public const string ENDPOINT_NAME = "Financial";

        private readonly IFinancialQueryStringHelper _queryStringHelper;

        public FinancialRequestFactory(ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            IFinancialQueryStringHelper queryStringHelper)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
        }

        public HttpRequestMessage CreateGetJournalsRequest(JournalRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/financial/journals";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }

        public HttpRequestMessage CreateGiftsRequest(GiftsRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/financial/gifts";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }

        public HttpRequestMessage CreateIsdInboundRequest(InternalServiceDeliveryInbound content)
        {
            var path = $"/{API_VERSION}/financial/submit/isdInbound";

            return CreateRequest(HttpMethod.Post, path, content);
        }

        public HttpRequestMessage CreateISPsRequest(ISPRequestOptions options) 
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/financial/isps";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }

        public HttpRequestMessage CreateIsdOutboundRequest(IsdOutboundRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/financial/isdOutbound";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }

        public HttpRequestMessage CreateGrantsRequest(GrantRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/financial/grants";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }

        public HttpRequestMessage CreateProjectsRequest(ProjectRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/financial/projects";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }
    }
}
