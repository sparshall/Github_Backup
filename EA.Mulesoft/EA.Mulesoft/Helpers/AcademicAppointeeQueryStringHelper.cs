using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Helpers
{
    public interface IAcademicAppointeeQueryStringHelper
    {
        string ConvertOptionsToQueryString(AcademicAppointeeRequestOptions options);
    }

    public class AcademicAppointeeQueryStringHelper : IAcademicAppointeeQueryStringHelper
    {
        private readonly IBaseQueryStringHelper _baseQueryStringHelper;

        public AcademicAppointeeQueryStringHelper(IBaseQueryStringHelper baseQueryStringHelper)
        {
            _baseQueryStringHelper = baseQueryStringHelper;
        }

        public string ConvertOptionsToQueryString(AcademicAppointeeRequestOptions options)
        {
            var baseQueryString = _baseQueryStringHelper.ConvertBaseOptionsToQueryString(options);

            var queryString = System.Web.HttpUtility
                .ParseQueryString(baseQueryString)
                .AppendParameterIfCondition(() => options.AsOfEffectiveDate.HasValue,
                    "AsOfEffectiveDate", options.AsOfEffectiveDate?.ToString(BaseQueryStringHelper.DATE_FORMAT))

                // BEGIN STOP-GAP PARAM (to be deprecated in lieu of "entry_date")
                .AppendParameterIfCondition(() => options.EntryDate.HasValue,
                    "AsOfEntryDateTime", options.EntryDate?.ToString(BaseQueryStringHelper.DATE_TIME_FORMAT))
                // END STOP-GAP PARAM (to be deprecated in lieu of "entry_date")

                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicTrack),
                    "AcademicTrack", options.AcademicTrack)
                /**
                 * The "ID" parameters should be filtered out and validated (AcademicAppointeeOptionsValidator)
                 * so they're not all added at the same time, creating an invalid API call.
                 */
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicAffiliateId),
                    "Academic_Affiliate_ID", options.AcademicAffiliateId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.AcademicPersonId),
                    "Academic_Person_ID", options.AcademicPersonId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.ContingentWorkerId),
                    "Contingent_Worker_ID", options.ContingentWorkerId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.StudentId),
                    "Student_ID", options.StudentId)
                .AppendParameterIfCondition(() => !string.IsNullOrEmpty(options.WorkerId),
                    "Worker_ID", options.WorkerId)
                /**
                 * The "By" entity parameters should be filtered out and validated (AcademicAppointeeOptionsValidator)
                 * so they're not all added at the same time, creating an invalid API call.
                 */
                .AppendParameterIfCondition(() => options.ByActiveRole,
                    "By_Active_Role", bool.TrueString.ToLowerInvariant())
                .AppendParameterIfCondition(() => options.ByAffiliate,
                    "By_Affiliate", options.ByAffiliate)
                .AppendParameterIfCondition(() => options.ByStudent,
                    "By_Student", bool.TrueString.ToLowerInvariant())
                .AppendParameterIfCondition(() => options.ByWorker,
                    "By_Worker", bool.TrueString.ToLowerInvariant())
                .AppendParameterIfCondition(() => options.IncludeAppointmentData,
                    "Include_AppointmentData", bool.TrueString.ToLowerInvariant())
                .AppendParameterIfCondition(() => options.IncludePersonalInformation,
                    "Include_PersonalInformationData", bool.TrueString.ToLowerInvariant())
                .AppendParameterIfCondition(() => options.IncludePersonIdentificationData,
                    "Include_PersonIdentificationData", bool.TrueString.ToLowerInvariant())
                .AppendParameterIfCondition(() => options.IncludePersonNameData,
                    "Include_PersonNameData", bool.TrueString.ToLowerInvariant())
                .AppendParameterIfCondition(() => options.IncludePhoto,
                    "Include_PhotoData", bool.TrueString.ToLowerInvariant())
                .AppendParameterIfCondition(() => options.IncludeReference,
                    "Include_Reference", bool.TrueString.ToLowerInvariant())
                .AppendParameterIfCondition(() => options.IncludeSSN,
                    "Include_SSN", bool.TrueString.ToLowerInvariant());

            return queryString.ToString();
        }
    }
}
