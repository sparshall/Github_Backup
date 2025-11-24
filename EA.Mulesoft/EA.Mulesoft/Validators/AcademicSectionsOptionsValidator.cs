using System.Collections.Generic;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Validators
{
    public interface IAcademicSectionsOptionsValidator : IBaseOptionsValidator
    {
        IList<string> ValidateAcademicSectionsRequestOptions(AcademicSectionsRequestOptions options);
    }

    public class AcademicSectionsOptionsValidator : BaseOptionsValidator, IAcademicSectionsOptionsValidator
    {
        public const string DELTA_FROM_INVALID = @"Start be greater than Today's date";
        public const string DELTA_FROM_REQUIRED = "Start is required when End is specified";
        public const string DELTA_RANGE_INVALID = "Delta DateRange Invalid";
        public const string DELTA_TO_INVALID = @"End cannot be greater than Today's date";
        public const string DELTA_TO_REQUIRED = "End is required when Start is specified";

        public IList<string> ValidateAcademicSectionsRequestOptions(AcademicSectionsRequestOptions options)
        {
            var errors = ValidateBaseOptions(options);

            CheckCondition(() => options.StartDate > options.EndDate, DELTA_RANGE_INVALID, errors);
            CheckCondition(() => DoBothDatesExist(options.StartDate, options.EndDate), DELTA_FROM_REQUIRED, errors);
            CheckCondition(() => DoBothDatesExist(options.EndDate, options.StartDate), DELTA_TO_REQUIRED, errors);

            return errors;
        }
    }
}
