using EA.Mulesoft.Models;
using EA.Mulesoft.Models.CustomExceptions;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Services;
using EA.Mulesoft.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Providers
{
    public interface IAthleticTeamProvider : IBaseProvider
    {
        Task<int> GetAthleticTeamsAsync(DbContext dbContext, Action callback = null);
        Task<int> GetAthleticTeamsAsync(AthleticTeamsRequestOptions options, DbContext dbContext, Action callback = null);
        Task<int> GetAthleticTeamMembershipsAsync(DbContext dbContext, Action callback = null);
        Task<int> GetAthleticTeamMembershipsAsync(AthleticTeamMembershipRequestOptions options, DbContext dbContext, Action callback = null);
    }
    public class AthleticTeamProvider : BaseProvider, IAthleticTeamProvider
    {
        private readonly IAthleticTeamService _academicService;
        private readonly IAthleticTeamOptionsValidator _academicOptionsValidator;

        public AthleticTeamProvider(IAthleticTeamService academicService, IAthleticTeamOptionsValidator academicOptionsValidator, ICorrelationIdManager correlationIdManager)
            : base(correlationIdManager)
        {
            _academicService = academicService;
            _academicOptionsValidator = academicOptionsValidator;
        }

        public async Task<int> GetAthleticTeamsAsync(DbContext dbContext, Action callback = null)
        {
            var result = await _academicService.GetAthleticTeamsAsync(dbContext, null, callback);
            return result;
        }

        public async Task<int> GetAthleticTeamsAsync(AthleticTeamsRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _academicOptionsValidator.ValidateAthleticTeamsOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _academicService.GetAthleticTeamsAsync(dbContext, options, callback);
            return result;
        }

        public async Task<int> GetAthleticTeamMembershipsAsync(DbContext dbContext, Action callback = null)
        {
            var result = await _academicService.GetAthleticTeamMembershipsAsync(dbContext, null, callback);
            return result;
        }

        public async Task<int> GetAthleticTeamMembershipsAsync(AthleticTeamMembershipRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var errors = _academicOptionsValidator.ValidateAthleticTeamMembershipOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _academicService.GetAthleticTeamMembershipsAsync(dbContext, options, callback);
            return result;
        }
    }
}
