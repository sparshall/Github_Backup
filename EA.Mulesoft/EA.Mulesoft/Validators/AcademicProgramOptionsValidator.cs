using EA.Mulesoft.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Validators
{
    public interface IAcademicProgramOptionsValidator : IBaseOptionsValidator
    {
        IList<string> ValidateOptions(AcademicProgramRequestOptions options);
        IList<string> ValidateOptions(AcademicProgramDetailRequestOptions options);
    }
    public class AcademicProgramOptionsValidator : BaseOptionsValidator, IAcademicProgramOptionsValidator
    {
        //public const string POS_REQUIRED = "Comma seperated list of program of study ID’s is required";

        public IList<string> ValidateOptions(AcademicProgramRequestOptions options)
        {
            var errors = ValidateBaseOptions(options);
            return errors;
        }

        public IList<string> ValidateOptions(AcademicProgramDetailRequestOptions options)
        {
            var errors = ValidateBaseOptions(options);
            return errors;
        }
    }
}
