using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Helpers
{
    public interface IAthleticTeamQueryStringHelper
    {
        string ConvertOptionsToQueryString(AthleticTeamsRequestOptions options);
        string ConvertOptionsToQueryString(AthleticTeamMembershipRequestOptions options);
    }
    public class AthleticTeamQueryStringHelper : IAthleticTeamQueryStringHelper
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public AthleticTeamQueryStringHelper(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }
        public string ConvertOptionsToQueryString(AthleticTeamsRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.StudentCohortId),
                    options.NameFromJsonProperty(nameof(AthleticTeamsRequestOptions.StudentCohortId)),
                    options.StudentCohortId);

            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(AthleticTeamMembershipRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AthleticTeamAssignmentId),
                    options.NameFromJsonProperty(nameof(AthleticTeamMembershipRequestOptions.AthleticTeamAssignmentId)),
                    options.AthleticTeamAssignmentId);

            return queryString.ToString();
        }
    }
}
