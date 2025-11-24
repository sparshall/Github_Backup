using System;
using System.Collections.Generic;
using EA.Mulesoft.Models;

namespace EA.Mulesoft
{
    public interface IBaseOptionsValidator
    {
        IList<string> ValidateBaseOptions(BaseRequestOptions options);
    }

    public class BaseOptionsValidator : IBaseOptionsValidator
    {
        public const string COUNT_INVALID = "Count must be a positive non-zero number";
        public const string ENTRY_DATE_INVALID = "Entry_Date cannot be greater than Today's date";
        public const string PAGE_INVALID = "Page must be a positive non-zero number";

        protected readonly IList<string> _errors = new List<string>();

        public IList<string> ValidateBaseOptions(BaseRequestOptions options)
        {
            CheckCondition(() => IsDateAfterToday(options.EntryDate), ENTRY_DATE_INVALID);
            CheckCondition(() => IsNegativeOrZero(options.Page), PAGE_INVALID);
            CheckCondition(() => IsNegativeOrZero(options.Count), COUNT_INVALID);

            return _errors;
        }

        protected static bool DoBothDatesExist(DateTimeOffset? left, DateTimeOffset? right)
        {
            return (left == null || !left.HasValue) && (right != null && right.HasValue);
        }

        protected static bool IsDateAfterToday(DateTimeOffset? date)
        {
            return date != null && date.HasValue && date > DateTimeOffset.UtcNow;
        }

        protected static bool IsNegativeOrZero(int? value)
        {
            return value != null && value.HasValue && value <= 0;
        }

        protected static bool IsInvalidString(string value)
        {
            return value != null && string.IsNullOrWhiteSpace(value);
        }

        protected void CheckCondition(Func<bool> validationCheck, string errorMessage)
        {
            if (validationCheck())
            {
                _errors.Add(errorMessage);
            }
        }

        protected void CheckCondition(Func<bool> validationCheck, string errorMessage, IList<string> errors)
        {
            if (validationCheck())
            {
                errors.Add(errorMessage);
            }
        }
    }
}