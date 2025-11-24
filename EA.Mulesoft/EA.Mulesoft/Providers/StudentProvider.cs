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
    public interface IStudentProvider : IBaseProvider
    {
        Task<int> GetStudentsAsync(StudentRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class StudentProvider : BaseProvider, IStudentProvider
    {
        private readonly IStudentOptionsValidator _studentOptionsValidator;
        private readonly IStudentService _studentService;

        public StudentProvider(IStudentService studentService, IStudentOptionsValidator studentOptionsValidator, ICorrelationIdManager correlationIdManager)
            : base(correlationIdManager)
        {
            _studentOptionsValidator = studentOptionsValidator;
            _studentService = studentService;
        }

        public async Task<int> GetStudentsAsync(StudentRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _studentOptionsValidator.ValidateStudentRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _studentService.GetStudentsAsync(options, dbContext, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }
    }
}
