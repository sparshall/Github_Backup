using System;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.CustomExceptions;
using EA.Mulesoft.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft
{
    public interface ISupplierProvider : IBaseProvider
    {
        [Obsolete("All endpoints are being transitioned to DbContext storage. Use the overload for this method instead.")]
        Task<SuppliersResponse> GetAllSuppliersAsync(SupplierRequestOptions options);

        Task<int> GetAllSuppliersAsync(SupplierRequestOptions options, DbContext dbContext, Action callback = null);

        Task<SupplierResponse> GetSupplierBySupplierIdAsync(string supplierId);

        Task<int> GetSupplierPaymentsAsync(SupplierPaymentRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class SupplierProvider : BaseProvider, ISupplierProvider
    {
        public const string SUPPLIER_ID_MISSING = "SupplierId must contain a value";

        private readonly ISupplierService _supplierService;
        private readonly ISupplierOptionsValidator _supplierValidator;

        public SupplierProvider(ISupplierService supplierService, ISupplierOptionsValidator supplierValidator, ICorrelationIdManager correlationIdManager)
            : base(correlationIdManager)
        {
            _supplierService = supplierService;
            _supplierValidator = supplierValidator;
        }

        public async Task<SuppliersResponse> GetAllSuppliersAsync(SupplierRequestOptions options)
        {
            var errors = _supplierValidator.ValidateSupplierRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            return await _supplierService.GetAllSuppliers(options);
        }

        public async Task<int> GetAllSuppliersAsync(SupplierRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _supplierValidator.ValidateSupplierRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            return await _supplierService.GetAllSuppliersAsync(options, dbContext, callback);
        }

        public async Task<SupplierResponse> GetSupplierBySupplierIdAsync(string supplierId)
        {
            var isValid = _supplierValidator.IsSupplierIdValid(supplierId);
            if (!isValid)
            {
                throw new MulesoftValidationException(SUPPLIER_ID_MISSING);
            }

            return await _supplierService.GetSupplierByIdAsync(supplierId);
        }

        public async Task<int> GetSupplierPaymentsAsync(SupplierPaymentRequestOptions options, DbContext dbContext, Action callback = null)
        {
            // No validation needed; all parameters are optional.
            return await _supplierService.GetSupplierPaymentsAsync(options, dbContext, callback);
        }
    }
}
