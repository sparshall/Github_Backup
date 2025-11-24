using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;

namespace EA.Mulesoft
{
    public interface ISupplierQueryStringHelper
    {
        string ConvertOptionsToQueryString(SupplierRequestOptions options);

        string ConvertOptionsToQueryString(SupplierPaymentRequestOptions options);
    }

    public class SupplierQueryStringHelper : ISupplierQueryStringHelper
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public SupplierQueryStringHelper(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }

        public string ConvertOptionsToQueryString(SupplierRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)
                .AppendParameterIfCondition(() => options.DeltaFrom != null,
                    options.NameFromJsonProperty(nameof(options.DeltaFrom)),
                    options.DeltaFrom?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => options.DeltaTo != null,
                    options.NameFromJsonProperty(nameof(options.DeltaTo)),
                    options.DeltaTo?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => !string.IsNullOrWhiteSpace(options.StatusCode),
                    options.NameFromJsonProperty(nameof(options.StatusCode)),
                    options.StatusCode)
                .AppendParameterIfCondition(() => !string.IsNullOrWhiteSpace(options.SupplierCategory),
                    options.NameFromJsonProperty(nameof(options.SupplierCategory)),
                    options.SupplierCategory)
                .AppendParameterIfCondition(() => !string.IsNullOrWhiteSpace(options.SupplierGroup),
                    options.NameFromJsonProperty(nameof(options.SupplierGroup)),
                    options.SupplierGroup)
                .AppendParameterIfCondition(() => !string.IsNullOrWhiteSpace(options.DUNSNumber),
                    options.NameFromJsonProperty(nameof(options.DUNSNumber)),
                    options.DUNSNumber);

            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(SupplierPaymentRequestOptions options)
        {
            var queryString = System.Web.HttpUtility
                .ParseQueryString(string.Empty)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.CompanyId),
                    options.NameFromJsonProperty(nameof(options.CompanyId)),
                    options.CompanyId)
                .AppendParameterIfCondition(() => options.DeltaFrom != null,
                    options.NameFromJsonProperty(nameof(options.DeltaFrom)),
                    options.DeltaFrom?.ToString(BaseQueryStringHelper.DATE_FORMAT))
                .AppendParameterIfCondition(() => options.DeltaTo != null,
                    options.NameFromJsonProperty(nameof(options.DeltaTo)),
                    options.DeltaTo?.ToString(BaseQueryStringHelper.DATE_FORMAT))
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.InvoiceTypeId),
                    options.NameFromJsonProperty(nameof(options.InvoiceTypeId)),
                    options.InvoiceTypeId);

            return queryString.ToString();
        }
    }
}
