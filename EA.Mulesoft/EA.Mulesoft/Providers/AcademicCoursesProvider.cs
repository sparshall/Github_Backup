using System;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.CustomExceptions;
using EA.Mulesoft.Services;
using EA.Mulesoft.Validators;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.Providers
{
    public interface IAcademicCoursesProvider : IBaseProvider
    {
        Task<int> GetAcademicCoursesAsync(AcademicCoursesRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class AcademicCoursesProvider : BaseProvider, IAcademicCoursesProvider
    {
        private readonly IAcademicCoursesOptionsValidator _academicCoursesOptionsValidator;
        private readonly IAcademicCoursesService _coursesService;

        public AcademicCoursesProvider(IAcademicCoursesService coursesService, IAcademicCoursesOptionsValidator academicCoursesOptionsValidator, ICorrelationIdManager correlationIdManager)
            : base(correlationIdManager)
        {
            _academicCoursesOptionsValidator = academicCoursesOptionsValidator;
            _coursesService = coursesService;
        }

        public async Task<int> GetAcademicCoursesAsync(AcademicCoursesRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _academicCoursesOptionsValidator.ValidateAcademicCoursesRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _coursesService.GetCoursesAsync(options, dbContext, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }
    }
}
