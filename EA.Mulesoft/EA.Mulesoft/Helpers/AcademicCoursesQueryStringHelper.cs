using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Helpers
{
    public interface IAcademicCoursesQueryStringHelper
    {
        string ConvertOptionsToQueryString(AcademicCoursesRequestOptions options);
    }

    public class AcademicCoursesQueryStringHelper : IAcademicCoursesQueryStringHelper
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public AcademicCoursesQueryStringHelper(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }

        public string ConvertOptionsToQueryString(AcademicCoursesRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)


                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.StudentCourseId),
                    options.NameFromJsonProperty(nameof(AcademicCoursesRequestOptions.StudentCourseId)),
                    options.StudentCourseId)

                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicUnitId),
                    options.NameFromJsonProperty(nameof(AcademicCoursesRequestOptions.AcademicUnitId)),
                    options.AcademicUnitId)

                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicUnitHierarchyId),
                    options.NameFromJsonProperty(nameof(AcademicCoursesRequestOptions.AcademicUnitHierarchyId)),
                    options.AcademicUnitHierarchyId)

                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicLevelId),
                    options.NameFromJsonProperty(nameof(AcademicCoursesRequestOptions.AcademicLevelId)),
                    options.AcademicLevelId)

                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.CourseSubjectId),
                    options.NameFromJsonProperty(nameof(AcademicCoursesRequestOptions.CourseSubjectId)),
                    options.CourseSubjectId);


            return queryString.ToString();
        }
    }
}
