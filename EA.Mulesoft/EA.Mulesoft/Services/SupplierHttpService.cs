using System.Net.Http;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;

namespace EA.Mulesoft
{
    public interface ISupplierHttpService : IHttpService
    {
        Task<SuppliersResponse> GetAllSuppliersAsync(SupplierRequestOptions options);

        Task<SupplierResponse> GetSupplierByIdAsync(string supplierId);

        Task<SupplierPaymentsResponse> GetSupplierPaymentsAsync(SupplierPaymentRequestOptions options);

        Task<SupplierPaymentsResponse> GetSupplierPaymentsFromUrlAsync(string url);

        Task<SuppliersResponse> GetSuppliersFromUrlAsync(string url);
    }

    public class SupplierHttpService : BaseHttpService, ISupplierHttpService
    {
        private readonly ISupplierRequestFactory _requestFactory;

        public SupplierHttpService(ISupplierRequestFactory requestFactory,
            IHttpClientWrapper httpClientWrapper,
            ILoggerWrapper<IHttpService> loggerWrapper,
            IMulesoftConfigurationProvider mulesoftConfigurationProvider,
            ICorrelationIdManager correlationIdManager)
            : base(httpClientWrapper, loggerWrapper, mulesoftConfigurationProvider, correlationIdManager)
        {
            _requestFactory = requestFactory;
        }

        public async Task<SuppliersResponse> GetAllSuppliersAsync(SupplierRequestOptions options)
        {
            var request = _requestFactory.CreateGetSuppliersRequest(options);
            return await CallEndpointWithRequest<SuppliersResponse>(request);
        }

        public async Task<SupplierResponse> GetSupplierByIdAsync(string supplierId)
        {
            var request = _requestFactory.CreateGetSupplierByIdRequest(supplierId);
            return await CallEndpointWithRequest<SupplierResponse>(request);
        }

        public async Task<SupplierPaymentsResponse> GetSupplierPaymentsAsync(SupplierPaymentRequestOptions options)
        {
            var request = _requestFactory.CreateGetSupplierPaymentRequest(options);
            return await CallEndpointWithRequest<SupplierPaymentsResponse>(request);
        }

        public async Task<SupplierPaymentsResponse> GetSupplierPaymentsFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            return await CallEndpointWithRequest<SupplierPaymentsResponse>(request);
        }

        public async Task<SuppliersResponse> GetSuppliersFromUrlAsync(string url)
        {
            var request = _requestFactory.CreateRequest(HttpMethod.Get, url);
            return await CallEndpointWithRequest<SuppliersResponse>(request);
        }
    }
}
