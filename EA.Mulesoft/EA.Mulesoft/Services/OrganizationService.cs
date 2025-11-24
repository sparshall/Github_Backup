using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Organizations;
using EA.Mulesoft.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.Services
{
    public interface IOrganizationService
    {
        Task<Organization> GetCostCenterByIdAsync(string id, bool includeHierarchyData);

        Task<CostCenterHierarchyResponse> GetCostCenterHierarchyAsync(CostCenterHierarchyRequestOptions options);

        Task<int> GetCostCenterHierarchyAsync(CostCenterHierarchyRequestOptions options, DbContext dbContext, Action callback = null);

        Task<int> GetCostCentersAsync(CostCentersRequestOptions options, DbContext dbContext, Action callback = null);

        Task<CostCenter> GetCostCenterWorktagAsync(string worktagId);

        Task<int> GetCostCenterWorktagsAsync(CostCenterWorktagsRequestOptions options, DbContext dbContext, Action callback = null);

        Task<Organization> GetOrganizationByIdAsync(string organizationId, bool includeHierarchy);

        Task<int> GetOrganizationsAsync(OrganizationRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class OrganizationService
        : BaseService<IOrganizationService>, IOrganizationService
    {
        public const string COSTCENTER_FAIL = "Failed to get single cost center from Mulesoft";
        public const string COSTCENTER_SUCCESS = "Successfully fetched single cost center from Mulesoft";
        public const string COSTCENTERS_FAIL = "Failed to get cost centers from Mulesoft";
        public const string COSTCENTERS_SUCCESS = "Successfully fetched cost centers from Mulesoft";
        public const string HIERARCHY_FAIL = "Failed to get cost center hierarchy information";
        public const string HIERARCHY_SUCCESS = "Successfully fetched cost center hierarchy information from Mulesoft";
        public const string ORGANIZATION_FAIL = "Failed to get single organization from Mulesoft";
        public const string ORGANIZATION_SUCCESS = "Successfully fetched single organization from Mulesoft";
        public const string ORGANIZATIONS_FAIL = "Failed to get organizations from Mulesoft";
        public const string ORGANIZATIONS_SUCCESS = "Successfully fetched organizations from Mulesoft";
        public const string WORKTAG_FAIL = "Failed to get single worktag from Mulesoft";
        public const string WORKTAG_SUCCESS = "Successfully fetched single worktag from Mulesoft";
        public const string WORKTAGS_FAIL = "Failed to get cost center worktags information";
        public const string WORKTAGS_SUCCESS = "Successfully fetched cost center worktags information from Mulesoft";

        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly IOrganizationHttpService _httpService;

        public OrganizationService(ILoggerWrapper<IOrganizationService> logger, IOrganizationHttpService httpService, ICorrelationIdManager correlationIdManager)
            : base(logger)
        {
            _correlationIdManager = correlationIdManager;
            _httpService = httpService;
        }

        public async Task<Organization> GetCostCenterByIdAsync(string id, bool includeHierarchyData)
        {
            try
            {
                var response = await _httpService.GetCostCenterByIdAsync(id, includeHierarchyData);

                LogInformation(COSTCENTER_SUCCESS);

                return response.Organization;
            }
            catch (Exception ex)
            {
                LogFatal(COSTCENTER_FAIL, ex);
                return null;
            }
        }

        public async Task<CostCenterHierarchyResponse> GetCostCenterHierarchyAsync(CostCenterHierarchyRequestOptions options)
        {
            try
            {
                var response = await _httpService.GetCostCenterHierarchyAsync(options);

                LogInformation(HIERARCHY_SUCCESS);

                return response;
            }
            catch (Exception ex)
            {
                LogFatal(HIERARCHY_FAIL, ex);
                return null;
            }
        }

        public async Task<int> GetCostCenterHierarchyAsync(CostCenterHierarchyRequestOptions options, DbContext dbContext, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<CostCenterHierarchy>(dbContext, CostCenterHierarchy.SCHEMA);

                var response = await _httpService.GetCostCenterHierarchyAsync(options);

                var recordsProcessed = response?.Data?.Count() ?? 0;

                // Create a new, disposable DbContext and add all results.
                using (var contextWrapper = DbContextWrapper<CostCenterHierarchy>.GetTransientDbContext(dbContext))
                {
                    
                    await contextWrapper.Set<CostCenterHierarchy>().AddRangeAsync(response.Data);

                    await SaveResultsToDatabaseAsync(contextWrapper);
                }

                LogInformation(HIERARCHY_SUCCESS);
                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(HIERARCHY_FAIL, ex);
                return -1;
            }
        }

        public async Task<int> GetCostCentersAsync(CostCentersRequestOptions options, DbContext dbContext, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<Organization>(dbContext, Organization.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                do
                {
                    // Fetch the next page of results.
                    var response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetCostCentersAsync(options) : _httpService.GetCostCentersFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }

                    // Create a new, disposable DbContext and add all organizations.
                    using (var contextWrapper = DbContextWrapper<Organization>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<Organization>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(COSTCENTERS_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(COSTCENTERS_FAIL, ex);
                return -1;
            }
        }

        public async Task<CostCenter> GetCostCenterWorktagAsync(string worktagId)
        {
            try
            {
                var response = await _httpService.GetCostCenterWorktagAsync(worktagId);

                LogInformation(WORKTAG_SUCCESS);

                return response.Data;
            }
            catch (Exception ex)
            {
                LogFatal(WORKTAG_FAIL, ex);
                return null;
            }
        }

        public async Task<int> GetCostCenterWorktagsAsync(CostCenterWorktagsRequestOptions options, DbContext dbContext, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<CostCenter>(dbContext, CostCenter.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                do
                {
                    // Fetch the next page of results.
                    var response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetCostCenterWorktagsAsync(options) : _httpService.GetCostCenterWorktagsFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }

                    // Create a new, disposable DbContext and add all cost centers.
                    using (var contextWrapper = DbContextWrapper<CostCenter>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<CostCenter>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;
                    options.Page += 1;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(WORKTAGS_SUCCESS);
                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(WORKTAGS_FAIL, ex);
                return -1;
            }
        }

        public async Task<Organization> GetOrganizationByIdAsync(string organizationId, bool includeHierarchy)
        {
            try
            {
                var response = await _httpService.GetOrganizationByIdAsync(organizationId, includeHierarchy);

                LogInformation(ORGANIZATION_SUCCESS);

                return response.Organization;
            }
            catch (Exception ex)
            {
                LogFatal(ORGANIZATION_FAIL, ex);
                return null;
            }
        }

        public async Task<int> GetOrganizationsAsync(OrganizationRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var organizationIdList = new List<string>();
            try
            {
                await InitializeDatabaseSchemaAsync<Organization>(dbContext, Organization.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                do
                {
                    // Fetch the next page of results.
                    var response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetOrganizationsAsync(options) : _httpService.GetOrganizationsFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }

                    var currentIds = response.Data.Select(a => a.OrganizationId);
                    // Find duplicates within the same page.
                    var duplicates = response.Data.GroupBy(a => a.OrganizationId).Where(g => g.Count() > 1).Select(g => g.Key);
                    if (duplicates.Any())
                    {
                        LogFatal(
                            $"{_correlationIdManager.CorrelationId} - Duplicate Organization IDs were found in response: {string.Join(',', duplicates)}",
                            new InvalidOperationException(string.Format(EFCORE_DUPLICATE_KEY, nameof(Organization), nameof(Organization.OrganizationId)))
                        );
                        return -1;
                    }

                    // Find duplicates within the scope of the method.
                    var overlap = organizationIdList.Intersect(currentIds).ToList();
                    if (overlap.Any())
                    {
                        LogFatal(
                            $"{_correlationIdManager.CorrelationId} - Duplicate Organization IDs were found between pages: {string.Join(',', overlap)}",
                            new InvalidOperationException(string.Format(EFCORE_DUPLICATE_KEY, nameof(Organization), nameof(Organization.OrganizationId)))
                        );
                        return -1;
                    }

                    organizationIdList.AddRange(currentIds);

                    // Create a new, disposable DbContext and add all organizations.
                    using (var contextWrapper = DbContextWrapper<Organization>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<Organization>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(ORGANIZATIONS_SUCCESS);
                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(ORGANIZATIONS_FAIL, ex);
                return -1;
            }
        }
    }
}
