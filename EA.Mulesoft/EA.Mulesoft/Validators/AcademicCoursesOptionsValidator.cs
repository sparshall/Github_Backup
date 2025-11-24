using System.Collections.Generic;
using EA.Mulesoft.Models;

namespace EA.Mulesoft.Validators
{
    public interface IAcademicCoursesOptionsValidator : IBaseOptionsValidator
    {
        IList<string> ValidateAcademicCoursesRequestOptions(AcademicCoursesRequestOptions options);
    }

    public class AcademicCoursesOptionsValidator : BaseOptionsValidator, IAcademicCoursesOptionsValidator
    {


        public IList<string> ValidateAcademicCoursesRequestOptions(AcademicCoursesRequestOptions options)
        {
            var errors = ValidateBaseOptions(options);

            return errors;
        }
    }
}
