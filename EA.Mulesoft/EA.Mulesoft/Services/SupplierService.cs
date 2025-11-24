using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Suppliers;
using EA.Mulesoft.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft
{
    public interface ISupplierService
    {
        Task<SuppliersResponse> GetAllSuppliers(SupplierRequestOptions options);

        Task<int> GetAllSuppliersAsync(SupplierRequestOptions options, DbContext dbContext, Action callback = null);

        Task<SupplierResponse> GetSupplierByIdAsync(string supplierId);

        Task<int> GetSupplierPaymentsAsync(SupplierPaymentRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public sealed class SupplierService
        : BaseService<ISupplierService>, ISupplierService
    {
        public const string PAYMENTS_FAIL = "Failed to get Supplier payments information";
        public const string PAYMENTS_SUCCESS = "Successfully fetched Supplier payments from Mulesoft";
        public const string MULTIPLE_SUPPLIER_FAIL = "Failed to get Supplier Information";
        public const string SINGLE_SUPPLIER_FAIL = "Failed to get information for provided supplierId";
        public const string MULTIPLE_SUPPLIER_SUCCESS = "Successfully fetched information from Mulesoft";
        public const string SINGLE_SUPPLIER_SUCCESS = "Successfully fetched Supplier from Mulesoft";

        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly ISupplierHttpService _httpService;

        public SupplierService(ILoggerWrapper<ISupplierService> logger, ISupplierHttpService httpService, ICorrelationIdManager correlationIdManager)
            : base(logger)
        {
            _correlationIdManager = correlationIdManager;
            _httpService = httpService;
        }

        public async Task<SuppliersResponse> GetAllSuppliers(SupplierRequestOptions options)
        {
            try
            {
                var response = await _httpService.GetAllSuppliersAsync(options);

                LogInformation(MULTIPLE_SUPPLIER_SUCCESS);

                return response;
            }
            catch (Exception e)
            {
                LogFatal(MULTIPLE_SUPPLIER_FAIL, e);
                return null;
            }
        }

        public async Task<int> GetAllSuppliersAsync(SupplierRequestOptions options, DbContext dbContext, Action callback = null)
        {
            IList<string> supplierIdList = new List<string>();
            try
            {
                await InitializeDatabaseSchemaAsync<Supplier>(dbContext, Supplier.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                SuppliersResponse response;
                do
                {
                    // Fetch the next page of results.
                    response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetAllSuppliersAsync(options) : _httpService.GetSuppliersFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }

                    var currentIds = response.Data.Select(s => s.SupplierId);
                    // Find duplicates within the same page.
                    var duplicates = response.Data.GroupBy(s => s.SupplierId).Where(g => g.Count() > 1).Select(g => g.Key);
                    if (duplicates.Any())
                    {
                        LogFatal(
                            $"{_correlationIdManager.CorrelationId} - Duplicate Supplier IDs were found in response: {string.Join(',', duplicates)}",
                            new InvalidOperationException(string.Format(EFCORE_DUPLICATE_KEY, nameof(Supplier), nameof(Supplier.SupplierId)))
                        );
                        return -1;
                    }

                    // Find duplicates within the scope of the method.
                    var overlap = supplierIdList.Intersect(currentIds).ToList();
                    if (overlap.Any())
                    {
                        LogFatal(
                            $"{_correlationIdManager.CorrelationId} - Duplicate Supplier IDs were found between pages: {string.Join(',', overlap)}",
                            new InvalidOperationException(string.Format(EFCORE_DUPLICATE_KEY, nameof(Supplier), nameof(Supplier.SupplierId)))
                        );
                        return -1;
                    }

                    supplierIdList.AddRange(currentIds);

                    // Create a new, disposable DbContext and add all results.
                    using (var contextWrapper = DbContextWrapper<Supplier>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<Supplier>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(MULTIPLE_SUPPLIER_SUCCESS);
                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(MULTIPLE_SUPPLIER_FAIL, ex);
                return -1;
            }
        }

        public async Task<SupplierResponse> GetSupplierByIdAsync(string supplierId)
        {
            try
            {
                var response = await _httpService.GetSupplierByIdAsync(supplierId);

                LogInformation(SINGLE_SUPPLIER_SUCCESS);

                return response;
            }
            catch (Exception e)
            {
                LogFatal(SINGLE_SUPPLIER_FAIL, e);
                return null;
            }
        }

        public async Task<int> GetSupplierPaymentsAsync(SupplierPaymentRequestOptions options, DbContext dbContext, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<SupplierPayment>(dbContext, SupplierPayment.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                SupplierPaymentsResponse response;
                do
                {
                    // Fetch the next page of results.
                    response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetSupplierPaymentsAsync(options) : _httpService.GetSupplierPaymentsFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }

                    // Create a new, disposable DbContext and add all results.
                    using (var contextWrapper = DbContextWrapper<SupplierPayment>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<SupplierPayment>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    nextPage = response?.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(PAYMENTS_SUCCESS);
                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(PAYMENTS_FAIL, ex);
                return -1;
            }
        }
    }
}
