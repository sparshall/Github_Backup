using System;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.CustomExceptions;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Organizations;
using EA.Mulesoft.Services;
using EA.Mulesoft.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace EA.Mulesoft.Providers
{
    public interface IOrganizationProvider : IBaseProvider
    {
        Task<Organization> GetCostCenterByIdAsync(string id, bool includeHierarchyData);

        Task<int> GetCostCenterHierarchyAsync(CostCenterHierarchyRequestOptions options, DbContext dbContext);

        Task<int> GetCostCentersAsync(CostCentersRequestOptions options, DbContext dbContext, Action callback = null);

        Task<CostCenter> GetCostCenterWorktagAsync(string worktagId);

        Task<int> GetCostCenterWorktagsAsync(CostCenterWorktagsRequestOptions options, DbContext dbContext, Action callback = null);

        Task<Organization> GetOrganizationByIdAsync(string organizationId, bool includeHierarchy);

        Task<int> GetOrganizationsAsync(OrganizationRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class OrganizationProvider : BaseProvider, IOrganizationProvider
    {
        private readonly IOrganizationService _organizationService;
        private readonly IOrganizationOptionsValidator _organizationOptionsValidator;

        public OrganizationProvider(IOrganizationService organizationService, IOrganizationOptionsValidator organizationOptionsValidator, ICorrelationIdManager correlationIdManager)
            : base(correlationIdManager)
        {
            _organizationService = organizationService;
            _organizationOptionsValidator = organizationOptionsValidator;
        }

        public async Task<Organization> GetCostCenterByIdAsync(string id, bool includeHierarchyData)
        {
            var result = await _organizationService.GetCostCenterByIdAsync(id, includeHierarchyData);
            return result;
        }

        public async Task<int> GetCostCenterHierarchyAsync(CostCenterHierarchyRequestOptions options, DbContext dbContext)
        {
            var result = await _organizationService.GetCostCenterHierarchyAsync(options, dbContext);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<int> GetCostCentersAsync(CostCentersRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _organizationOptionsValidator.ValidateCostCentersRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _organizationService.GetCostCentersAsync(options, dbContext, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<CostCenter> GetCostCenterWorktagAsync(string worktagId)
        {
            var result = await _organizationService.GetCostCenterWorktagAsync(worktagId);
            return result;
        }

        public async Task<int> GetCostCenterWorktagsAsync(CostCenterWorktagsRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var result = await _organizationService.GetCostCenterWorktagsAsync(options, dbContext, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<Organization> GetOrganizationByIdAsync(string organizationId, bool includeHierarchy)
        {
            var result = await _organizationService.GetOrganizationByIdAsync(organizationId, includeHierarchy);
            return result;
        }

        public async Task<int> GetOrganizationsAsync(OrganizationRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var result = await _organizationService.GetOrganizationsAsync(options, dbContext, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }
    }
}
