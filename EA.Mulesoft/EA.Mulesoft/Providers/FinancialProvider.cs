using System;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.CustomExceptions;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Financial;
using EA.Mulesoft.Services;
using EA.Mulesoft.Validators;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.Providers
{
    public interface IFinancialProvider : IBaseProvider
    {
        Task<int> GetGiftsAsync(GiftsRequestOptions options, DbContext dbContext, Action callback = null);

        Task<int> GetIsdOutboundAsync(IsdOutboundRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema = true);

        Task<int> GetJournalsAsync(JournalRequestOptions options, DbContext dbContext, Action callback = null);

        Task<int> GetISPsAsync(ISPRequestOptions options, DbContext dbContext, Action callback = null);

        Task<IsdInboundResponse> PostIsdInboundAsync(InternalServiceDeliveryInbound value);
        Task<int> GetGrantsAsync(GrantRequestOptions options, DbContext dbContext, Action callback = null);
        Task<int> GetProjectsAsync(ProjectRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class FinancialProvider : BaseProvider, IFinancialProvider
    {
        private readonly IFinancialService _financialService;
        private readonly IFinancialOptionsValidator _financialOptionsValidator;

        public FinancialProvider(IFinancialService financialService, IFinancialOptionsValidator financialOptionsValidator, ICorrelationIdManager correlationIdManager)
            : base(correlationIdManager)
        {
            _financialService = financialService;
            _financialOptionsValidator = financialOptionsValidator;
        }

        public async Task<int> GetGiftsAsync(GiftsRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _financialOptionsValidator.ValidateBaseOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _financialService.GetGiftsAsync(options, dbContext, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<int> GetIsdOutboundAsync(IsdOutboundRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema = true)
        {
            var errors = _financialOptionsValidator.ValidateBaseOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _financialService.GetIsdOutboundAsync(options, dbContext, callback, resetSchema);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<int> GetJournalsAsync(JournalRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _financialOptionsValidator.ValidateJournalRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _financialService.GetJournalsAsync(options, dbContext, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<int> GetISPsAsync(ISPRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _financialOptionsValidator.ValidateBaseOptions(options);

            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _financialService.GetISPsAsync(options, dbContext, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;

        }

        public async Task<IsdInboundResponse> PostIsdInboundAsync(InternalServiceDeliveryInbound value)
        {
            return await _financialService.PostIsdInboundAsync(value);
        }

        public async Task<int> GetGrantsAsync(GrantRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _financialOptionsValidator.ValidateBaseOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _financialService.GetGrantsAsync(options, dbContext, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<int> GetProjectsAsync(ProjectRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _financialOptionsValidator.ValidateProjectRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _financialService.GetProjectsAsync(options, dbContext, callback);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }
    }
}
