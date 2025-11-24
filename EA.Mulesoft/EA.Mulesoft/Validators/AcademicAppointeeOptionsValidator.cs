using System.Collections.Generic;
using System.Linq;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Validators
{
    public interface IAcademicAppointeeOptionsValidator : IBaseOptionsValidator
    {
        IList<string> ValidateOptions(AcademicAppointeeRequestOptions options);
    }

    public class AcademicAppointeeOptionsValidator : BaseOptionsValidator, IAcademicAppointeeOptionsValidator
    {
        public const string BY_ENTITY_OPTIONS_INVALID = "Retrieval by entity type options are mutually exclusive.";
        public const string MULTIPLE_IDS_NOT_ALLOWED = "Only one type of ID is allowed.";

        public IList<string> ValidateOptions(AcademicAppointeeRequestOptions options)
        {
            var errors = ValidateBaseOptions(options);

            if (
                NotNullOrEmptyCount(
                    options.AcademicAffiliateId,
                    options.AcademicPersonId,
                    options.ContingentWorkerId,
                    options.StudentId,
                    options.WorkerId) > 1
                )
            {
                errors.Add(MULTIPLE_IDS_NOT_ALLOWED);
            }

            if (
                TrueCount(
                    options.ByActiveRole,
                    options.ByAffiliate,
                    options.ByStudent,
                    options.ByWorker) > 1
                )
            {
                errors.Add(BY_ENTITY_OPTIONS_INVALID);
            }

            return errors;
        }

        private int NotNullOrEmptyCount(params string[] values)
        {
            if (values == null || values.Length == 0)
            {
                return 0;
            }

            return values.Count(v => !string.IsNullOrEmpty(v));
        }

        private int TrueCount(params bool[] values)
        {
            if (values == null || values.Length == 0)
            {
                return 0;
            }

            return values.Count(v => v);
        }
    }
}
