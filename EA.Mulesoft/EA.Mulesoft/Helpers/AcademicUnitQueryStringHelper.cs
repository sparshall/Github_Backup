using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Helpers
{
    public interface IAcademicUnitQueryStringHelper
    {
        string ConvertOptionsToQueryString(AcademicUnitRequestOptions options);
    }

    public class AcademicUnitQueryStringHelper : IAcademicUnitQueryStringHelper
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public AcademicUnitQueryStringHelper(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }

        public string ConvertOptionsToQueryString(AcademicUnitRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)
                .AppendParameterIfCondition(() => options.EffectiveDate.HasValue,
                    options.NameFromJsonProperty(nameof(options.EffectiveDate)),
                    options.EffectiveDate?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => options.IncludeReference,
                    options.NameFromJsonProperty(nameof(options.IncludeReference)),
                    bool.TrueString.ToLowerInvariant());

            return queryString.ToString();
        }
    }
}
