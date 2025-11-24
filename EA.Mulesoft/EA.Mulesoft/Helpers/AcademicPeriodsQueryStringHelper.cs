using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Helpers
{
    public interface IAcademicPeriodsQueryStringHelper
    {
        string ConvertOptionsToQueryString(AcademicPeriodsRequestOptions options);
        string ConvertOptionsToQueryString(AcademicPeriodDetailsRequestOptions options);
    }

    public class AcademicPeriodsQueryStringHelper : IAcademicPeriodsQueryStringHelper
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public AcademicPeriodsQueryStringHelper(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }

        public string ConvertOptionsToQueryString(AcademicPeriodsRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)

                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicPeriodId),
                    options.NameFromJsonProperty(nameof(AcademicPeriodsRequestOptions.AcademicPeriodId)),
                    options.AcademicPeriodId);

            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(AcademicPeriodDetailsRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)

                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicPeriodId),
                    options.NameFromJsonProperty(nameof(AcademicPeriodDetailsRequestOptions.AcademicPeriodId)),
                    options.AcademicPeriodId)
                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.StandardAcademicPeriodId),
                    options.NameFromJsonProperty(nameof(AcademicPeriodDetailsRequestOptions.StandardAcademicPeriodId)),
                    options.StandardAcademicPeriodId)
                    ;

            return queryString.ToString();
        }
    }
}
