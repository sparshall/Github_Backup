using System;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.CustomExceptions;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Services;
using EA.Mulesoft.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace EA.Mulesoft.Providers
{
    public interface IPersonProvider : IBaseProvider
    {
        Task<PersonId> GetPersonIdAsync(string personId, PersonIdType idType);

        Task<int> GetPersonIdsAsync(PersonIdRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema = true);
    }

    public class PersonProvider : BaseProvider, IPersonProvider
    {
        private readonly IPersonService _personService;
        private readonly IPersonOptionsValidator _personOptionsValidator;

        public PersonProvider(IPersonService personService, IPersonOptionsValidator personOptionsValidator, ICorrelationIdManager correlationIdManager)
            : base(correlationIdManager)
        {
            _personService = personService;
            _personOptionsValidator = personOptionsValidator;
        }

        public async Task<PersonId> GetPersonIdAsync(string personId, PersonIdType idType)
        {
            return await _personService.GetPersonIdAsync(personId, idType);
        }

        public async Task<int> GetPersonIdsAsync(PersonIdRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema = true)
        {
            var errors = _personOptionsValidator.ValidateBaseOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            return await _personService.GetAllPersonIdsAsync(options, dbContext, callback, resetSchema);
        }
    }
}
