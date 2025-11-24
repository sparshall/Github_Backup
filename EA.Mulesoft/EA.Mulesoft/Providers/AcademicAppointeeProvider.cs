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
    public interface IAcademicAppointeeProvider : IBaseProvider
    {
        Task<int> GetAcademicAppointeesAsync(AcademicAppointeeRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class AcademicAppointeeProvider : BaseProvider, IAcademicAppointeeProvider
    {
        private readonly IAcademicAppointeeOptionsValidator _optionsValidator;
        private readonly IAcademicAppointeeService _academicAppointeeService;

        public AcademicAppointeeProvider(ICorrelationIdManager correlationIdManager,
            IAcademicAppointeeService academicAppointeeService,
            IAcademicAppointeeOptionsValidator optionsValidator)
            : base(correlationIdManager)
        {
            _optionsValidator = optionsValidator;
            _academicAppointeeService = academicAppointeeService;
        }

        public async Task<int> GetAcademicAppointeesAsync(AcademicAppointeeRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _optionsValidator.ValidateOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _academicAppointeeService.GetAcademicAppointeesAsync(options, dbContext, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }
    }
}
