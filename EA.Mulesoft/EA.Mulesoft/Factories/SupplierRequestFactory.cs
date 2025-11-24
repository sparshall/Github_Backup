using System.Net.Http;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;

namespace EA.Mulesoft
{
    public interface ISupplierRequestFactory
    {
        HttpRequestMessage CreateGetSuppliersRequest(SupplierRequestOptions options);

        HttpRequestMessage CreateGetSupplierByIdRequest(string supplierId);

        HttpRequestMessage CreateGetSupplierPaymentRequest(SupplierPaymentRequestOptions options);

        HttpRequestMessage CreateRequest(HttpMethod method, string url);
    }

    public class SupplierRequestFactory : BaseRequestFactory, ISupplierRequestFactory
    {
        public const string ENDPOINT_NAME = "Supplier";

        private readonly ISupplierQueryStringHelper _queryStringHelper;

        public SupplierRequestFactory(ISupplierQueryStringHelper queryStringHelper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ISecretsProvider secretsProvider,
            IAuthorizationService authorizationService)
            : base(secretsProvider, authorizationService, mulesoftConfigurationProvider)
        {
            _queryStringHelper = queryStringHelper;
        }

        public HttpRequestMessage CreateGetSuppliersRequest(SupplierRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/supplier/suppliers";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }

        public HttpRequestMessage CreateGetSupplierByIdRequest(string supplierId)
        {
            var path = $"/{API_VERSION}/supplier/suppliers/{supplierId}";

            return CreateRequestForPath(path);
        }

        public HttpRequestMessage CreateGetSupplierPaymentRequest(SupplierPaymentRequestOptions options)
        {
            var queryString = _queryStringHelper.ConvertOptionsToQueryString(options);

            var path = $"/{API_VERSION}/supplier/payments";

            return CreateRequestForPath($"{path}{queryString.PrependIfNotNullOrEmpty(QUERY_STRING_SEPARATOR)}");
        }
    }
}
