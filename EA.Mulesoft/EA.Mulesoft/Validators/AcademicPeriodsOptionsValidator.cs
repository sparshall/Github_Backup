using System.Collections.Generic;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Validators
{
    public interface IAcademicPeriodsOptionsValidator : IBaseOptionsValidator
    {
        IList<string> ValidateAcademicPeriodsRequestOptions(AcademicPeriodsRequestOptions options);
        IList<string> ValidateAcademicPeriodDetailsRequestOptions(AcademicPeriodDetailsRequestOptions options);
    }

    public class AcademicPeriodsOptionsValidator : BaseOptionsValidator, IAcademicPeriodsOptionsValidator
    {

        public IList<string> ValidateAcademicPeriodsRequestOptions(AcademicPeriodsRequestOptions options)
        {
            var errors = ValidateBaseOptions(options);

            return errors;
        }

        public IList<string> ValidateAcademicPeriodDetailsRequestOptions(AcademicPeriodDetailsRequestOptions options)
        {
            var errors = ValidateBaseOptions(options);

            return errors;
        }
    }
}
