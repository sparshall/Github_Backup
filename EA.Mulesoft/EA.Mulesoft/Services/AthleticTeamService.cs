using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Wrappers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Services
{
    public interface IAthleticTeamService
    {
        Task<int> GetAthleticTeamsAsync(DbContext dbContext, AthleticTeamsRequestOptions options = null, Action callback = null);
        Task<int> GetAthleticTeamMembershipsAsync(DbContext dbContext, AthleticTeamMembershipRequestOptions options = null, Action callback = null);
    }
    public class AthleticTeamService : BaseService<IAthleticTeamService>, IAthleticTeamService
    {
        public const string ATHLETIC_FAIL = "Failed to get athletic teams from Mulesoft";
        public const string ATHLETIC_SUCCESS = "Successfully fetched athletic teams from Mulesoft";
        public const string ATHLETICMEMBERSHIP_FAIL = "Failed to get athletic team membership from Mulesoft";
        public const string ATHLETICMEMBERSHIP_SUCCESS = "Successfully fetched athletic team membership from Mulesoft";

        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly IAthleticTeamHttpService _httpService;

        public AthleticTeamService(ILoggerWrapper<IAthleticTeamService> logger, IAthleticTeamHttpService httpService, ICorrelationIdManager correlationIdManager)
            : base(logger)
        {
            _correlationIdManager = correlationIdManager;
            _httpService = httpService;
        }

        public async Task<int> GetAthleticTeamsAsync(DbContext dbContext, AthleticTeamsRequestOptions options = null, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<AthleticTeam>(dbContext, AthleticTeam.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                do
                {
                    var response = await (string.IsNullOrEmpty(nextPage) 
                        ? options == null
                        ? _httpService.GetAthleticTeamsAsync() 
                        : _httpService.GetAthleticTeamsAsync(options)
                        : _httpService.GetAthleticTeamsFromUrlAsync(nextPage));

                    var currentRecords = response?.Data?.Count() ?? 0;
                    recordsProcessed += currentRecords;
                    if (currentRecords == 0)
                    {
                        break;
                    }

                    using (var contextWrapper = DbContextWrapper<AthleticTeam>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<AthleticTeam>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }
                    callback?.Invoke();

                    nextPage = response.Links?.Next;
                }
                while (!string.IsNullOrEmpty(nextPage));

                LogInformation(ATHLETIC_SUCCESS);
                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(ATHLETIC_FAIL, ex);
                return -1;
            }
        }

        public async Task<int> GetAthleticTeamMembershipsAsync(DbContext dbContext, AthleticTeamMembershipRequestOptions options = null, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<AthleticTeamMembership>(dbContext, AthleticTeamMembership.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                do
                {
                    var response = await (string.IsNullOrEmpty(nextPage)
                        ? options == null
                        ? _httpService.GetAthleticTeamMembershipsAsync()
                        : _httpService.GetAthleticTeamMembershipsAsync(options)
                        : _httpService.GetAthleticTeamMembershipsFromUrlAsync(nextPage));

                    var currentRecords = response?.Data?.Count() ?? 0;
                    recordsProcessed += currentRecords;
                    if (currentRecords == 0)
                    {
                        break;
                    }

                    using (var contextWrapper = DbContextWrapper<AthleticTeamMembership>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<AthleticTeamMembership>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }
                    callback?.Invoke();

                    nextPage = response.Links?.Next;
                }
                while (!string.IsNullOrEmpty(nextPage));

                LogInformation(ATHLETICMEMBERSHIP_SUCCESS);
                return recordsProcessed;

            }
            catch (Exception ex)
            {
                LogFatal(ATHLETICMEMBERSHIP_FAIL, ex);
                return -1;
            }
        }
    }
}
