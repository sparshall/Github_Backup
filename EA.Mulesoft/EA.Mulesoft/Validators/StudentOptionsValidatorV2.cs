using System.Collections.Generic;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Validators
{
    public interface IStudentOptionsValidatorV2 : IBaseOptionsValidator
    {
        IList<string> ValidateStudentRequestOptions(StudentRequestOptionsV2 options);
        IList<string> ValidateStudentHousingRequestOptions(StudentHousingRequestOptions options);
        IList<string> ValidateStudentImigrationRequestOptions(StudentImigrationRequestOptions options);
    }

    public class StudentOptionsValidatorV2 : BaseOptionsValidator, IStudentOptionsValidatorV2
    {
        public const string DELTA_FROM_INVALID = "DeltaFrom cannot be greater than Today's date";
        public const string DELTA_FROM_REQUIRED = "DeltaFrom is required when DeltaTo is specified";
        public const string DELTA_RANGE_INVALID = "Delta DateRange Invalid";
        public const string DELTA_TO_INVALID = @"DeltaTo cannot be greater than Today's date";
        public const string DELTA_TO_REQUIRED = "DeltaTo is required when DeltaFrom is specified";

        public IList<string> ValidateStudentRequestOptions(StudentRequestOptionsV2 options)
        {
            var errors = ValidateBaseOptions(options);

            CheckCondition(() => options.DeltaFrom > options.DeltaTo, DELTA_RANGE_INVALID, errors);
            CheckCondition(() => DoBothDatesExist(options.DeltaFrom, options.DeltaTo), DELTA_FROM_REQUIRED, errors);
            CheckCondition(() => DoBothDatesExist(options.DeltaTo, options.DeltaFrom), DELTA_TO_REQUIRED, errors);
            CheckCondition(() => IsDateAfterToday(options.DeltaTo), DELTA_TO_INVALID, errors);
            CheckCondition(() => IsDateAfterToday(options.DeltaFrom), DELTA_FROM_INVALID, errors);

            return errors;
        }

        public IList<string> ValidateStudentHousingRequestOptions(StudentHousingRequestOptions options)
        {
            return ValidateBaseOptions(options);
        }

        public IList<string> ValidateStudentImigrationRequestOptions(StudentImigrationRequestOptions options)
        {
            return ValidateBaseOptions(options);
        }
    }
}
