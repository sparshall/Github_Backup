using System.Collections.Generic;
using EA.Mulesoft.Models;

namespace EA.Mulesoft
{
    public interface IWorkerOptionsValidator : IBaseOptionsValidator
    {
        IList<string> ValidateWorkerRequestOptions(WorkerRequestOptions options);
    }

    public class WorkerOptionsValidator : BaseOptionsValidator, IWorkerOptionsValidator
    {
        public const string DELTA_FROM_INVALID = @"DeltaFrom cannot be greater than Today's date";
        public const string DELTA_FROM_REQUIRED = "DeltaFrom is required when DeltaTo is specified";
        public const string DELTA_RANGE_INVALID = "Delta DateRange Invalid";
        public const string DELTA_TO_INVALID = @"DeltaTo cannot be greater than Today's date";
        public const string DELTA_TO_REQUIRED = "DeltaTo is required when DeltaFrom is specified";
        public const string ORGANIZATION_ID_INVALID = "OrganizationId is Invalid";

        public IList<string> ValidateWorkerRequestOptions(WorkerRequestOptions options)
        {
            var errors = ValidateBaseOptions(options);

            CheckCondition(() => options.DeltaFrom > options.DeltaTo, DELTA_RANGE_INVALID, errors);
            CheckCondition(() => DoBothDatesExist(options.DeltaFrom, options.DeltaTo), DELTA_FROM_REQUIRED, errors);
            CheckCondition(() => DoBothDatesExist(options.DeltaTo, options.DeltaFrom), DELTA_TO_REQUIRED, errors);
            CheckCondition(() => IsDateAfterToday(options.DeltaTo), DELTA_TO_INVALID, errors);
            CheckCondition(() => IsDateAfterToday(options.DeltaFrom), DELTA_FROM_INVALID, errors);

            if (options.OrganizationId != null && string.IsNullOrWhiteSpace(options.OrganizationId))
            {
                errors.Add(ORGANIZATION_ID_INVALID);
            }
            return errors;
        }
    }
}
