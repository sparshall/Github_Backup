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
    public interface IAcademicPeriodsProvider : IBaseProvider
    {
        Task<int> GetAcademicPeriodsAsync(AcademicPeriodsRequestOptions options, DbContext dbContext, Action callback = null);
        Task<int> GetAcademicPeriodDetailsAsync(AcademicPeriodDetailsRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class AcademicPeriodsProvider : BaseProvider, IAcademicPeriodsProvider
    {
        private readonly IAcademicPeriodsOptionsValidator _academicPeriodsOptionsValidator;
        private readonly IAcademicPeriodsService _PeriodsService;

        public AcademicPeriodsProvider(IAcademicPeriodsService PeriodsService, IAcademicPeriodsOptionsValidator academicPeriodsOptionsValidator, ICorrelationIdManager correlationIdManager)
            : base(correlationIdManager)
        {
            _academicPeriodsOptionsValidator = academicPeriodsOptionsValidator;
            _PeriodsService = PeriodsService;
        }

        public async Task<int> GetAcademicPeriodsAsync(AcademicPeriodsRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _academicPeriodsOptionsValidator.ValidateAcademicPeriodsRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _PeriodsService.GetPeriodsAsync(options, dbContext, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<int> GetAcademicPeriodDetailsAsync(AcademicPeriodDetailsRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _academicPeriodsOptionsValidator.ValidateAcademicPeriodDetailsRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _PeriodsService.GetPeriodDetailsAsync(options, dbContext, callback);

            return result;
        }
    }
}
