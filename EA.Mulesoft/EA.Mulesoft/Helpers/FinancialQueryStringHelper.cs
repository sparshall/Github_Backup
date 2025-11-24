using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Helpers
{
    public interface IFinancialQueryStringHelper
    {
        string ConvertOptionsToQueryString(GiftsRequestOptions options);

        string ConvertOptionsToQueryString(IsdOutboundRequestOptions options);

        string ConvertOptionsToQueryString(JournalRequestOptions options);

        string ConvertOptionsToQueryString(ISPRequestOptions options);
        string ConvertOptionsToQueryString(GrantRequestOptions options);
        string ConvertOptionsToQueryString(ProjectRequestOptions options);
    }

    public class FinancialQueryStringHelper : IFinancialQueryStringHelper
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public FinancialQueryStringHelper(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }

        public string ConvertOptionsToQueryString(GiftsRequestOptions options)
        {
            var queryString = System.Web.HttpUtility
                .ParseQueryString(_baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty);

            queryString.AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.GiftId),
                options.NameFromJsonProperty(nameof(options.GiftId)),
                options.GiftId);

            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(ISPRequestOptions options) 
        {
            var queryString = System.Web.HttpUtility
                .ParseQueryString(_baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty);

            queryString.AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.ISPId),
                options.NameFromJsonProperty(nameof(options.ISPId)),
                options.ISPId);

            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(IsdOutboundRequestOptions options)
        {
            var queryString = System.Web.HttpUtility
                .ParseQueryString(_baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty);

            queryString
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.ApprovedByWorkerId),
                    options.NameFromJsonProperty(nameof(options.ApprovedByWorkerId)),
                    options.ApprovedByWorkerId)
                .AppendParameterIfCondition(() => options.AsOfEffectiveDate != null,
                    options.NameFromJsonProperty(nameof(options.AsOfEffectiveDate)),
                    options.AsOfEffectiveDate?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.CompanyId),
                    options.NameFromJsonProperty(nameof(options.CompanyId)),
                    options.CompanyId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.CreatedByWorkerId),
                    options.NameFromJsonProperty(nameof(options.CreatedByWorkerId)),
                    options.CreatedByWorkerId)
                .AppendParameterIfCondition(() => options.DocumentDateOnOrAfter != null,
                    options.NameFromJsonProperty(nameof(options.DocumentDateOnOrAfter)),
                    options.DocumentDateOnOrAfter?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => options.DocumentDateOnOrBefore != null,
                    options.NameFromJsonProperty(nameof(options.DocumentDateOnOrBefore)),
                    options.DocumentDateOnOrBefore?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.DocumentStatus),
                    options.NameFromJsonProperty(nameof(options.DocumentStatus)),
                    options.DocumentStatus)
                .AppendParameterIfCondition(() => options.AsOfEntryDate != null,
                    options.NameFromJsonProperty(nameof(options.AsOfEntryDate)),
                    options.AsOfEntryDate?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.InterCompanyInternalServiceDelivery),
                    options.NameFromJsonProperty(nameof(options.InterCompanyInternalServiceDelivery)),
                    options.InterCompanyInternalServiceDelivery)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.InternalCatalogId),
                    options.NameFromJsonProperty(nameof(options.InternalCatalogId)),
                    options.InternalCatalogId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.IsdId),
                    options.NameFromJsonProperty(nameof(options.IsdId)),
                    options.IsdId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.IspId),
                    options.NameFromJsonProperty(nameof(options.IspId)),
                    options.IspId);

            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(JournalRequestOptions options)
        {
            var queryString = System.Web.HttpUtility
                .ParseQueryString(string.Empty);

            queryString
                .AppendParameterIfCondition(() => options.AccountingDateFrom != null,
                    options.NameFromJsonProperty(nameof(options.AccountingDateFrom)),
                    options.AccountingDateFrom?.ToString(BaseQueryStringHelper.DATE_FORMAT))
                .AppendParameterIfCondition(() => options.AccountingDateTo != null,
                    options.NameFromJsonProperty(nameof(options.AccountingDateTo)),
                    options.AccountingDateTo?.ToString(BaseQueryStringHelper.DATE_FORMAT))
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.BookId),
                    options.NameFromJsonProperty(nameof(options.BookId)),
                    options.BookId)
                .AppendParameterIfCondition(() => options.DeltaFrom != null,
                    options.NameFromJsonProperty(nameof(options.DeltaFrom)),
                    options.DeltaFrom?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => options.DeltaTo != null,
                    options.NameFromJsonProperty(nameof(options.DeltaTo)),
                    options.DeltaTo?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.JournalEntryId),
                    options.NameFromJsonProperty(nameof(options.JournalEntryId)),
                    options.JournalEntryId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.JournalId),
                    options.NameFromJsonProperty(nameof(options.JournalId)),
                    options.JournalId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.JournalSourceId),
                    options.NameFromJsonProperty(nameof(options.JournalSourceId)),
                    options.JournalSourceId)
                .AppendParameterIfCondition(() => options.JournalStatus != null,
                    options.NameFromJsonProperty(nameof(options.JournalStatus)),
                    options.JournalStatus?.FromEnumMember())
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.LedgerAccountId),
                    options.NameFromJsonProperty(nameof(options.LedgerAccountId)),
                    options.LedgerAccountId)
                .AppendParameterIfCondition(() => options.UseReport,
                    options.NameFromJsonProperty(nameof(options.UseReport)),
                    bool.TrueString.ToLowerInvariant())
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.Worktag),
                    options.NameFromJsonProperty(nameof(options.Worktag)),
                    options.Worktag);

            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(GrantRequestOptions options)
        {
            var queryString = System.Web.HttpUtility
                .ParseQueryString(_baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty);

            queryString.AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.GrantId),
                options.NameFromJsonProperty(nameof(options.GrantId)),
                options.GrantId);

            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(ProjectRequestOptions options)
        {
            var queryString = System.Web.HttpUtility
                .ParseQueryString(_baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty);

            queryString.AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.ProjectId),
                    options.NameFromJsonProperty(nameof(options.ProjectId)),
                    options.ProjectId)
            .AppendParameterIfCondition(() => options.EffectiveDate != null,
                    options.NameFromJsonProperty(nameof(options.EffectiveDate)),
                    options.EffectiveDate?.ToString(BaseQueryStringHelper.DATE_FORMAT))
            .AppendParameterIfCondition(() => options.StartDateFrom != null,
                    options.NameFromJsonProperty(nameof(options.StartDateFrom)),
                    options.StartDateFrom?.ToString(BaseQueryStringHelper.DATE_FORMAT))
            .AppendParameterIfCondition(() => options.StartDateThrough != null,
                    options.NameFromJsonProperty(nameof(options.StartDateThrough)),
                    options.StartDateThrough?.ToString(BaseQueryStringHelper.DATE_FORMAT))
            .AppendParameterIfCondition(() => options.EndDateFrom != null,
                    options.NameFromJsonProperty(nameof(options.EndDateFrom)),
                    options.EndDateFrom?.ToString(BaseQueryStringHelper.DATE_FORMAT))
            .AppendParameterIfCondition(() => options.EndDateThrough != null,
                    options.NameFromJsonProperty(nameof(options.EndDateThrough)),
                    options.EndDateThrough?.ToString(BaseQueryStringHelper.DATE_FORMAT))
            .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.ProjectStatus),
                    options.NameFromJsonProperty(nameof(options.ProjectStatus)),
                    options.ProjectStatus)
            .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.ProjectGroupId),
                    options.NameFromJsonProperty(nameof(options.ProjectGroupId)),
                    options.ProjectGroupId)
            .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.ProjectHierarchyId),
                    options.NameFromJsonProperty(nameof(options.ProjectHierarchyId)),
                    options.ProjectHierarchyId)
            .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.Worktag),
                    options.NameFromJsonProperty(nameof(options.Worktag)),
                    options.Worktag)
            ;

            return queryString.ToString();
        }
    }
}
