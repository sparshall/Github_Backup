using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EA.Mulesoft.Wrappers;

namespace EA.Mulesoft.Services
{
    public interface IBadgeMasterService
    {
        Task<int> GetBadgeMasterAsync(BadgeMasterRequestOptions options, DbContext dbContext, Action callback = null);
    }
    public class BadgeMasterService : BaseService<IBadgeMasterService>, IBadgeMasterService
    {
        private readonly IBadgeMasterHttpService _httpService;
        public const string BADGE_MASTER_FAIL = "Failed to get BadgeMaster from Mulesoft";
        public const string BADGE_MASTER_SUCCESS = "Successfully fetched BadgeMaster from Mulesoft";

        public BadgeMasterService(ILoggerWrapper<IBadgeMasterService> logger, IBadgeMasterHttpService httpService)
            : base(logger)
        {
            _httpService = httpService;
        }

        public async Task<int> GetBadgeMasterAsync(BadgeMasterRequestOptions options, DbContext dbContext, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<BadgeMaster>(dbContext, BadgeMaster.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                do
                {
                    var response = await (string.IsNullOrEmpty(nextPage)
                        ? _httpService.GetBadgeMasterAsync(options)
                        : _httpService.GetBadgeMasterFromUrlAsync(nextPage));

                    var currentRecords = response?.Data?.Count() ?? 0;
                    recordsProcessed += currentRecords;
                    if (currentRecords == 0)
                    {
                        break;
                    }

                    using (var contextWrapper = DbContextWrapper<BadgeMaster>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<BadgeMaster>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }
                    callback?.Invoke();

                    nextPage = response.Links?.Next;
                } 
                while (!string.IsNullOrEmpty(nextPage));

                LogInformation(BADGE_MASTER_SUCCESS);
                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(BADGE_MASTER_FAIL, ex);
                return -1;
            }
        }
    }
}
