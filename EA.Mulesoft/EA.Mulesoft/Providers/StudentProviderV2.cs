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
    public interface IStudentProviderV2 : IBaseProvider
    {
        Task<int> GetStudentsAsync(StudentRequestOptionsV2 options, DbContext dbContext, Action callback = null, bool ignoreDuplicates = false, bool resetSchema = true);
        Task<int> GetStudentHousingAsync(StudentHousingRequestOptions options, DbContext dbContext, Action callback = null);
        Task<int> GetStudentImigrationAsync(StudentImigrationRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class StudentProviderV2 : BaseProvider, IStudentProviderV2
    {
        private readonly IStudentOptionsValidatorV2 _studentOptionsValidator;
        private readonly IStudentServiceV2 _studentService;

        public StudentProviderV2(IStudentServiceV2 studentService, IStudentOptionsValidatorV2 studentOptionsValidator, ICorrelationIdManager correlationIdManager)
            : base(correlationIdManager)
        {
            _studentOptionsValidator = studentOptionsValidator;
            _studentService = studentService;
        }

        public async Task<int> GetStudentsAsync(StudentRequestOptionsV2 options, DbContext dbContext, Action callback = null, bool ignoreDuplicates = false, bool resetSchema = true)
        {
            var errors = _studentOptionsValidator.ValidateStudentRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _studentService.GetStudentsAsync(options, dbContext, callback, ignoreDuplicates, resetSchema);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<int> GetStudentHousingAsync(StudentHousingRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _studentOptionsValidator.ValidateStudentHousingRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _studentService.GetStudentHousingAsync(options, dbContext, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<int> GetStudentImigrationAsync(StudentImigrationRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _studentOptionsValidator.ValidateStudentImigrationRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }
            var result = await _studentService.GetStudentImigrationAsync(options, dbContext, callback);

            return result;
        }
    }
}
