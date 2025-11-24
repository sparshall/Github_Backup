using System.Collections.Generic;
using System.Linq;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;
using Microsoft.EntityFrameworkCore.Internal;

namespace EA.Mulesoft.Helpers
{
    public interface IOrganizationQueryStringHelper
    {
        string ConvertOptionsToQueryString(CostCenterHierarchyRequestOptions options);

        string ConvertOptionsToQueryString(CostCentersRequestOptions options);

        string ConvertOptionsToQueryString(CostCenterWorktagsRequestOptions options);

        string ConvertOptionsToQueryString(OrganizationRequestOptions options);
    }

    public class OrganizationQueryStringHelper : IOrganizationQueryStringHelper
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public OrganizationQueryStringHelper(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }

        public string ConvertOptionsToQueryString(CostCenterHierarchyRequestOptions options)
        {
            var queryString = System.Web.HttpUtility
                .ParseQueryString(string.Empty)
                .AppendParameterIfCondition(() => !string.IsNullOrWhiteSpace(options.CostCenterId),
                    "CostCenter_id",
                    options.CostCenterId)
                .AppendParameterIfCondition(() => !string.IsNullOrWhiteSpace(options.HierarchyId),
                    "Hierarchy_id",
                    options.HierarchyId);

            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(CostCentersRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)
                .AppendParameterIfCondition(() => options.DeltaFrom != null,
                    options.NameFromJsonProperty(nameof(CostCentersRequestOptions.DeltaFrom)),
                    options.DeltaFrom?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => options.DeltaTo != null,
                    options.NameFromJsonProperty(nameof(CostCentersRequestOptions.DeltaTo)),
                    options.DeltaTo?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => options.EffectiveDate != null,
                    options.NameFromJsonProperty(nameof(CostCentersRequestOptions.EffectiveDate)),
                    options.EffectiveDate?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameter(options.NameFromJsonProperty(nameof(CostCentersRequestOptions.IncludeHierarchyData)),
                    options.IncludeHierarchyData.ToLower());

            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(CostCenterWorktagsRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)
                .AppendParameter("Include_Reference", options.IncludeReference.ToLower())
                .AppendParameter("Include_SimpleCostCenterData", options.IncludeSimpleCostCenterData.ToLower());

            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(OrganizationRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)
                .AppendParameterIfCondition(() => options.DeltaFrom != null,
                    "delta_from",
                    options.DeltaFrom?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => options.DeltaTo != null,
                    "delta_through",
                    options.DeltaTo?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => options.EffectiveDate != null,
                    "effective_date",
                    options.EffectiveDate?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameter("Include_Hierarchy_Data", options.IncludeHierarchyData.ToLower())
                .AppendParameterIfCondition(() => options.OrganizationType?.Any() == true,
                    "OrganizationType",
                    string.Join(',', options.OrganizationType?.Select(o => o.FromEnumMember()) ?? new List<string>()));

            return queryString.ToString();
        }
    }
}
