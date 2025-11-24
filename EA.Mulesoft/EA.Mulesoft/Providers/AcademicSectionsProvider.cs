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
    public interface IAcademicSectionsProvider : IBaseProvider
    {
        Task<int> GetAcademicSectionsAsync(AcademicSectionsRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class AcademicSectionsProvider : BaseProvider, IAcademicSectionsProvider
    {
        private readonly IAcademicSectionsOptionsValidator _academicSectionsOptionsValidator;
        private readonly IAcademicSectionsService _SectionsService;

        public AcademicSectionsProvider(IAcademicSectionsService SectionsService, IAcademicSectionsOptionsValidator academicSectionsOptionsValidator, ICorrelationIdManager correlationIdManager)
            : base(correlationIdManager)
        {
            _academicSectionsOptionsValidator = academicSectionsOptionsValidator;
            _SectionsService = SectionsService;
        }

        public async Task<int> GetAcademicSectionsAsync(AcademicSectionsRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _academicSectionsOptionsValidator.ValidateAcademicSectionsRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _SectionsService.GetSectionsAsync(options, dbContext, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }
    }
}
