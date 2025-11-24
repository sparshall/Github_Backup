using EA.Mulesoft.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Validators
{
    public interface IBadgeMasterOptionsValidator
    {
        IList<string> ValidateBadgeMasterOptions(BadgeMasterRequestOptions options);
    }
    public class BadgeMasterOptionsValidator : BaseOptionsValidator, IBadgeMasterOptionsValidator
    {
        public const string DELTA_FROM_INVALID = "DeltaFrom cannot be greater than Today's date";

        public IList<string> ValidateBadgeMasterOptions(BadgeMasterRequestOptions options)
        {
            var errors = ValidateBaseOptions(options);

            CheckCondition(() => IsDateAfterToday(options.DeltaFrom), DELTA_FROM_INVALID, errors);
            return errors;
        }
    }
}
