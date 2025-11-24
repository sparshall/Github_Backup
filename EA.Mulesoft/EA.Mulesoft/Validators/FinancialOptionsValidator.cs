using System.Collections.Generic;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Validators
{
    public interface IFinancialOptionsValidator : IBaseOptionsValidator
    {
        IList<string> ValidateJournalRequestOptions(JournalRequestOptions options);
        IList<string> ValidateProjectRequestOptions(ProjectRequestOptions options);
    }

    public class FinancialOptionsValidator : BaseOptionsValidator, IFinancialOptionsValidator
    {
        public const string ACCT_FROM_INVALID = @"AccountingDateFrom cannot be greater than Today's date";
        public const string ACCT_FROM_REQUIRED = "AccountingDateFrom is required when AccountingDateTo is specified";
        public const string ACCT_RANGE_INVALID = "Accounting Date Range Invalid";
        public const string ACCT_TO_INVALID = @"AccountingDateTo cannot be greater than Today's date";
        public const string ACCT_TO_REQUIRED = "AccountingDateTo is required when AccountingDateFrom is specified";

        public const string ACCT_DELTA_EXCLUSIVE = "AccountingDate and DeltaDate are mutually exclusive. Use one or the other.";

        public const string DELTA_FROM_INVALID = @"DeltaFrom cannot be greater than Today's date";
        public const string DELTA_FROM_REQUIRED = "DeltaFrom is required when DeltaTo is specified";
        public const string DELTA_RANGE_INVALID = "Delta DateRange Invalid";
        public const string DELTA_TO_INVALID = @"DeltaTo cannot be greater than Today's date";
        public const string DELTA_TO_REQUIRED = "DeltaTo is required when DeltaFrom is specified";

        public IList<string> ValidateJournalRequestOptions(JournalRequestOptions options)
        {
            var errors = new List<string>();

            CheckCondition(() => options.DeltaFrom > options.DeltaTo, DELTA_RANGE_INVALID, errors);
            CheckCondition(() => DoBothDatesExist(options.DeltaFrom, options.DeltaTo), DELTA_FROM_REQUIRED, errors);
            CheckCondition(() => DoBothDatesExist(options.DeltaTo, options.DeltaFrom), DELTA_TO_REQUIRED, errors);
            CheckCondition(() => IsDateAfterToday(options.DeltaTo), DELTA_TO_INVALID, errors);
            CheckCondition(() => IsDateAfterToday(options.DeltaFrom), DELTA_FROM_INVALID, errors);

            CheckCondition(() => options.AccountingDateFrom > options.AccountingDateTo, ACCT_RANGE_INVALID, errors);
            CheckCondition(() => DoBothDatesExist(options.AccountingDateFrom, options.AccountingDateTo), ACCT_FROM_REQUIRED, errors);
            CheckCondition(() => DoBothDatesExist(options.AccountingDateTo, options.AccountingDateFrom), ACCT_TO_REQUIRED, errors);
            CheckCondition(() => IsDateAfterToday(options.AccountingDateTo), ACCT_TO_INVALID, errors);
            CheckCondition(() => IsDateAfterToday(options.AccountingDateFrom), ACCT_FROM_INVALID, errors);

            if (options.DeltaFrom.HasValue && options.AccountingDateFrom.HasValue)
            {
                errors.Add(ACCT_DELTA_EXCLUSIVE);
            }

            return errors;
        }

        public IList<string> ValidateProjectRequestOptions(ProjectRequestOptions options)
        {
            var errors = ValidateBaseOptions(options);

            return errors;
        }
    }
}
