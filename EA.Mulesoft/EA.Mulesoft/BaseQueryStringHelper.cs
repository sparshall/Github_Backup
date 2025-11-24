using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;

namespace EA.Mulesoft
{
    public interface IBaseQueryStringHelper
    {
        string ConvertBaseOptionsToQueryString(BaseRequestOptions baseOptions);
    }

    public class BaseQueryStringHelper : IBaseQueryStringHelper
    {
        public const string DATE_FORMAT = "yyyy-MM-dd";
        public const string DATE_TIME_FORMAT = "yyyy-MM-ddTHH:mm:ssZ";

        public string ConvertBaseOptionsToQueryString(BaseRequestOptions baseOptions)
        {
            var queryString = System.Web.HttpUtility
                .ParseQueryString(string.Empty)
                .AppendParameterIfCondition(() => baseOptions.EntryDate.HasValue,
                    baseOptions.NameFromJsonProperty(nameof(baseOptions.EntryDate)),
                    baseOptions.EntryDate?.ToString(DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => baseOptions.Page.HasValue,
                    baseOptions.NameFromJsonProperty(nameof(baseOptions.Page)),
                    baseOptions.Page)
                .AppendParameterIfCondition(() => baseOptions.Count.HasValue,
                    baseOptions.NameFromJsonProperty(nameof(baseOptions.Count)),
                    baseOptions.Count)
                .AppendParameterIfCondition(() => baseOptions.IncludeStatistics,
                    baseOptions.NameFromJsonProperty(nameof(baseOptions.IncludeStatistics)),
                    1);

            return queryString.ToString();
        }
    }
}
