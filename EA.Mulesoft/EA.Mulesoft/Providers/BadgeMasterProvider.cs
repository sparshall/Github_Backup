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
    public interface IBadgeMasterProvider : IBaseProvider
    {
        Task<int> GetBadgeMasterAsync(BadgeMasterRequestOptions options, DbContext dbContext, Action callback = null);
    }
    public class BadgeMasterProvider : BaseProvider, IBadgeMasterProvider
    {
        private readonly IBadgeMasterService _badgeMasterService;
        private readonly IBadgeMasterOptionsValidator _optionsValidator;
        public BadgeMasterProvider(IBadgeMasterService badgeMasterService, IBadgeMasterOptionsValidator optionsValidator, ICorrelationIdManager correlationIdManager) 
            : base(correlationIdManager)
        {
            _badgeMasterService = badgeMasterService;
            _optionsValidator = optionsValidator;
        }
        public async Task<int> GetBadgeMasterAsync(BadgeMasterRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _optionsValidator.ValidateBadgeMasterOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }
            var result = await _badgeMasterService.GetBadgeMasterAsync(options, dbContext, callback);
            return result;
        }
    }
}
