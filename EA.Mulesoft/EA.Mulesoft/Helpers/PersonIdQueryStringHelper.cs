using System.Collections.Generic;
using System.Linq;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;
using Microsoft.EntityFrameworkCore.Internal;

namespace EA.Mulesoft.Helpers
{
    public interface IPersonIdQueryStringHelper
    {
        string ConvertOptionsToQueryString(PersonIdRequestOptions options);
    }

    public class PersonIdQueryStringHelper : IPersonIdQueryStringHelper
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public PersonIdQueryStringHelper(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }

        public string ConvertOptionsToQueryString(PersonIdRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)
                .AppendParameterIfCondition(() => options.Filters?.Any() == true,
                    "Filters",
                    string.Join(',', options.Filters ?? new List<string>()))
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.Email),
                    options.NameFromJsonProperty(nameof(PersonIdRequestOptions.Email)),
                    options.Email)
                .AppendParameterIfCondition(() => options.UniversalIds?.Count > 0,
                    options.NameFromJsonProperty(nameof(PersonIdRequestOptions.UniversalIds)),
                    string.Join(',', options.UniversalIds ?? new List<string>()));

            return queryString.ToString();
        }
    }
}
