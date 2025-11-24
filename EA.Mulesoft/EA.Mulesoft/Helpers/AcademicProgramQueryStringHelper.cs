using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Helpers
{
    public interface IAcademicProgramQueryStringHelper
    {
        string ConvertOptionsToQueryString(AcademicProgramRequestOptions options);
        string ConvertOptionsToQueryString(AcademicProgramDetailRequestOptions options);
    }
    public class AcademicProgramQueryStringHelper : IAcademicProgramQueryStringHelper
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public AcademicProgramQueryStringHelper(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }

        public string ConvertOptionsToQueryString(AcademicProgramRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)

                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.ProgramOfStudyId),
                    options.NameFromJsonProperty(nameof(AcademicProgramRequestOptions.ProgramOfStudyId)),
                    options.ProgramOfStudyId)

                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.ProgramOfStudyCode),
                    options.NameFromJsonProperty(nameof(AcademicProgramRequestOptions.ProgramOfStudyCode)),
                    options.ProgramOfStudyCode)

                .AppendParameterIfCondition(() => options.EffectiveDate.HasValue, 
                    options.NameFromJsonProperty(nameof(AcademicProgramRequestOptions.EffectiveDate)),
                    options.EffectiveDate?.ToString(BaseQueryStringHelper.DATE_FORMAT));

            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(AcademicProgramDetailRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)

                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.ProgramOfStudyId),
                    options.NameFromJsonProperty(nameof(AcademicProgramDetailRequestOptions.ProgramOfStudyId)),
                    options.ProgramOfStudyId);

            return queryString.ToString();
        }
    }
}
