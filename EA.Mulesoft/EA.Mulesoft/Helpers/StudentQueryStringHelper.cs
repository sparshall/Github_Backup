using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Helpers
{
    public interface IStudentQueryStringHelper
    {
        string ConvertOptionsToQueryString(StudentRequestOptions options);
    }

    public class StudentQueryStringHelper : IStudentQueryStringHelper
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public StudentQueryStringHelper(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }

        public string ConvertOptionsToQueryString(StudentRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)
                .AppendParameter(options.NameFromJsonProperty(nameof(StudentRequestOptions.IncludeSimpleStudentData)), options.IncludeSimpleStudentData.Value)
                .AppendParameterIfCondition(() => options.DeltaFrom.HasValue,
                    options.NameFromJsonProperty(nameof(StudentRequestOptions.DeltaFrom)),
                    options.DeltaFrom?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => options.DeltaTo.HasValue,
                    options.NameFromJsonProperty(nameof(StudentRequestOptions.DeltaTo)),
                    options.DeltaTo?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.EnrollmentStatus),
                    options.NameFromJsonProperty(nameof(StudentRequestOptions.EnrollmentStatus)),
                    options.EnrollmentStatus)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.IdType),
                    options.NameFromJsonProperty(nameof(StudentRequestOptions.IdType)),
                    options.IdType)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.LastName),
                    options.NameFromJsonProperty(nameof(StudentRequestOptions.LastName)),
                    options.LastName)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.PrimeDiv),
                    options.NameFromJsonProperty(nameof(StudentRequestOptions.PrimeDiv)),
                    options.PrimeDiv)
                .AppendParameterIfCondition(() => !string.IsNullOrWhiteSpace(options.StudentId),
                    options.NameFromJsonProperty(nameof(StudentRequestOptions.StudentId)),
                    options.StudentId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.StudentType),
                    options.NameFromJsonProperty(nameof(StudentRequestOptions.StudentType)),
                    options.StudentType);

            return queryString.ToString();
        }
    }
}
