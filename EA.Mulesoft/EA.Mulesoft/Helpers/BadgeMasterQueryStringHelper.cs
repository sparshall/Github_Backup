using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Helpers
{
    public interface IBadgeMasterQueryStringHelper
    {
        string ConvertOptionsToQueryString(BadgeMasterRequestOptions options);
    }
    public class BadgeMasterQueryStringHelper : IBadgeMasterQueryStringHelper
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public BadgeMasterQueryStringHelper(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }
        public string ConvertOptionsToQueryString(BadgeMasterRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)
                .AppendParameterIfCondition(() => options.DeltaFrom.HasValue,
                    options.NameFromJsonProperty(nameof(BadgeMasterRequestOptions.DeltaFrom)),
                    options.DeltaFrom?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT));

            return queryString.ToString();
        }
    }
}
