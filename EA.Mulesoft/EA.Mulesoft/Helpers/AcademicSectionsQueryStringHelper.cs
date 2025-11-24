using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Helpers
{
    public interface IAcademicSectionsQueryStringHelper
    {
        string ConvertOptionsToQueryString(AcademicSectionsRequestOptions options);
    }

    public class AcademicSectionsQueryStringHelper : IAcademicSectionsQueryStringHelper
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public AcademicSectionsQueryStringHelper(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }

        public string ConvertOptionsToQueryString(AcademicSectionsRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)


                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.StudentCourseSectionId),
                    options.NameFromJsonProperty(nameof(AcademicSectionsRequestOptions.StudentCourseSectionId)),
                    options.StudentCourseSectionId)

                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.StudentCourseId),
                    options.NameFromJsonProperty(nameof(AcademicSectionsRequestOptions.StudentCourseId)),
                    options.StudentCourseId)

                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.SectionListingId),
                    options.NameFromJsonProperty(nameof(AcademicSectionsRequestOptions.SectionListingId)),
                    options.SectionListingId)

                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.OfferingStatusId),
                    options.NameFromJsonProperty(nameof(AcademicSectionsRequestOptions.OfferingStatusId)),
                    options.OfferingStatusId)

                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.LocationId),
                    options.NameFromJsonProperty(nameof(AcademicSectionsRequestOptions.LocationId)),
                    options.LocationId)

                    .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicPeriodId),
                    options.NameFromJsonProperty(nameof(AcademicSectionsRequestOptions.AcademicPeriodId)),
                    options.AcademicPeriodId)

                    .AppendParameterIfCondition(() => options.StartDate != null,
                    options.NameFromJsonProperty(nameof(AcademicSectionsRequestOptions.StartDate)),
                    options.StartDate?.ToString(BaseQueryStringHelper.DATE_FORMAT))

                    .AppendParameterIfCondition(() => options.EndDate != null,
                    options.NameFromJsonProperty(nameof(AcademicSectionsRequestOptions.EndDate)),
                    options.EndDate?.ToString(BaseQueryStringHelper.DATE_FORMAT))

                    ;


            return queryString.ToString();
        }
    }
}
