using EA.Mulesoft.Models;
using EA.Mulesoft.Models.CustomExceptions;
using EA.Mulesoft.Services;
using EA.Mulesoft.Validators;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Providers
{
    public interface IAcademicProgramProvider : IBaseProvider
    {
        Task<int> GetAcademicProgramsAsync(AcademicProgramRequestOptions options, DbContext dbContext, Action callback = null);
        Task<int> GetAcademicProgramsAsync(DbContext dbContext, Action callback = null);
        Task<int> GetAcademicProgramDetailsAsync(AcademicProgramDetailRequestOptions options, DbContext dbContext, Action callback = null);
    }
    public class AcademicProgramProvider : BaseProvider, IAcademicProgramProvider
    {
        private readonly IAcademicProgramOptionsValidator _optionsValidator;
        private readonly IAcademicProgramService _academicProgramService;

        public AcademicProgramProvider(ICorrelationIdManager correlationIdManager,
            IAcademicProgramService academicAppointeeService,
            IAcademicProgramOptionsValidator optionsValidator)
            : base(correlationIdManager)
        {
            _optionsValidator = optionsValidator;
            _academicProgramService = academicAppointeeService;
        }

        public async Task<int> GetAcademicProgramsAsync(AcademicProgramRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _optionsValidator.ValidateOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _academicProgramService.GetAcademicProgramsAsync(dbContext, options, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<int> GetAcademicProgramsAsync(DbContext dbContext, Action callback = null)
        {
            var result = await _academicProgramService.GetAcademicProgramsAsync(dbContext, null, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<int> GetAcademicProgramDetailsAsync(AcademicProgramDetailRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _optionsValidator.ValidateOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _academicProgramService.GetAcademicProgramDetailsAsync(dbContext, options, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }
    }
}
