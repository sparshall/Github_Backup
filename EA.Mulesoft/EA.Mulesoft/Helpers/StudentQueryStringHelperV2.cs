using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Helpers
{
    public interface IStudentQueryStringHelperV2
    {
        string ConvertOptionsToQueryString(StudentRequestOptionsV2 options);
        string ConvertOptionsToQueryString(StudentHousingRequestOptions options);
        string ConvertOptionsToQueryString(StudentImigrationRequestOptions options);
    }

    public class StudentQueryStringHelperV2 : IStudentQueryStringHelperV2
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public StudentQueryStringHelperV2(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }

        public string ConvertOptionsToQueryString(StudentRequestOptionsV2 options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)
                //.AppendParameter(options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.IncludeSimpleStudentData)), options.IncludeSimpleStudentData.Value)
                .AppendParameterIfCondition(() => options.DeltaFrom.HasValue,
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.DeltaFrom)),
                    options.DeltaFrom?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => options.DeltaTo.HasValue,
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.DeltaTo)),
                    options.DeltaTo?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.EnrollmentStatus),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.EnrollmentStatus)),
                    options.EnrollmentStatus)

                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicPerson_id),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.AcademicPerson_id)),
                    options.AcademicPerson_id)

                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.Universal_Id),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.Universal_Id)),
                    options.Universal_Id)

                 .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicUnit_id),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.AcademicUnit_id)),
                    options.AcademicUnit_id)

                 .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicLevel_id),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.AcademicLevel_id)),
                    options.AcademicLevel_id)


                 .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.ProgramOfStudy_id),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.ProgramOfStudy_id)),
                    options.ProgramOfStudy_id)

                 .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.POS_AU),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.POS_AU)),
                    options.POS_AU)


                //.AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.LastName),
                //    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.LastName)),
                //    options.LastName)
                //.AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.PrimeDiv),
                //    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.PrimeDiv)),
                //    options.PrimeDiv)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.StudentId),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.StudentId)),
                    options.StudentId)
                //.AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.StudentType),
                //    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.StudentType)),
                //    options.StudentType)

                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.School_id),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.School_id)),
                    options.School_id)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.Campus),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.Campus)),
                    options.Campus)
                .AppendParameterIfCondition(() => (options.isActive.HasValue),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.isActive)),
                    options.isActive.ToString().ToLower())
                .AppendParameterIfCondition(() => (options.isCurrent.HasValue),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.isCurrent)),
                    options.isCurrent.ToString().ToLower())
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.LastName),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.LastName)),
                    options.LastName)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.PrefLastName),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.PrefLastName)),
                    options.PrefLastName)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.BirthDate),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.BirthDate)),
                    options.BirthDate)

                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.api_datasource),
                    options.NameFromJsonProperty(nameof(StudentRequestOptionsV2.api_datasource)),
                    options.api_datasource);

            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(StudentHousingRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.StudentHousingId),
                    options.NameFromJsonProperty(nameof(StudentHousingRequestOptions.StudentHousingId)),
                    options.StudentHousingId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.UniversalId),
                    options.NameFromJsonProperty(nameof(StudentHousingRequestOptions.UniversalId)),
                    options.UniversalId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.StudentId),
                    options.NameFromJsonProperty(nameof(StudentHousingRequestOptions.StudentId)),
                    options.StudentId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicPersonId),
                    options.NameFromJsonProperty(nameof(StudentHousingRequestOptions.AcademicPersonId)),
                    options.AcademicPersonId);
            
            return queryString.ToString();
        }

        public string ConvertOptionsToQueryString(StudentImigrationRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options) ?? string.Empty;

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.StudentImmigration_id),
                    options.NameFromJsonProperty(nameof(StudentImigrationRequestOptions.StudentImmigration_id)),
                    options.StudentImmigration_id);

            return queryString.ToString();
        }

    }
}
