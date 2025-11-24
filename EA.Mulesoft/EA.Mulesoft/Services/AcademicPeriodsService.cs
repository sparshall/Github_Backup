using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.Services
{
    public interface IAcademicPeriodsService
    {
        /// <summary>
        /// Gets <see cref="Student"/> results from the Mulesoft API and saves them to a database using the specified <see cref="DbContext"/> instance,
        /// invoking the optional callback <see cref="Action"/> after saving each page.
        /// </summary>
        /// <param name="options">A <see cref="StudentRequestOptions"/> instance containing the paging and processing instructions for the results.</param>
        /// <param name="dbContext">A <see cref="DbContext"/> instance through which database operations will be performed.</param>
        /// <param name="callback">An optional <see cref="Action"/> delegate to be executed after each page of results is saved.</param>
        /// <returns>An <see cref="int"/> value containing the total number of records processed.</returns>
        Task<int> GetPeriodsAsync(AcademicPeriodsRequestOptions options, DbContext dbContext, Action callback = null);
        Task<int> GetPeriodDetailsAsync(AcademicPeriodDetailsRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class AcademicPeriodsService : BaseService<IAcademicPeriodsService>, IAcademicPeriodsService
    {
        public const string PeriodS_FAIL = "Failed to get Periods from Mulesoft";
        public const string PeriodS_SUCCESS = "Successfully Periods from Mulesoft";

        public const string PERIODDETAIL_FAIL = "Failed to get Period Details from Mulesoft";
        public const string PERIODDETAIL_SUCCESS = "Successfully fetched Period Details from Mulesoft";

        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly IAcademicPeriodsHttpService _httpService;

        public AcademicPeriodsService(ILoggerWrapper<IAcademicPeriodsService> logger, IAcademicPeriodsHttpService httpService, ICorrelationIdManager correlationIdManager)
            : base(logger)
        {
            _correlationIdManager = correlationIdManager;
            _httpService = httpService;
        }

        public async Task<int> GetPeriodsAsync(AcademicPeriodsRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var PeriodIdsList = new List<string>();
            try
            {
                await InitializeDatabaseSchemaAsync<AcademicPeriod>(dbContext, AcademicPeriod.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                AcademicPeriodsResponse response;
                do
                {
                    // Fetch the next page of results.
                    response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetPeriodsAsync(options) : _httpService.GetPeriodsFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }

                    var currentIds = response.Data.Select(s => s.AcademicPeriodId);
                    // Find duplicates within the same page.
                    var duplicates = response.Data.GroupBy(s => s.AcademicPeriodId).Where(g => g.Count() > 1).Select(g => g.Key);
                    if (duplicates.Any())
                    {
                        LogFatal(
                            $"{_correlationIdManager.CorrelationId} - Duplicate Period IDs were found in response: {string.Join(',', duplicates)}",
                            new InvalidOperationException("The instance of entity type 'Period' cannot be tracked because another instance with the same key value for {'PeriodId'} is already being tracked.")
                        );
                        return -1;
                    }

                    // Find duplicates within the scope of the method.
                    var overlap = PeriodIdsList.Intersect(currentIds).ToList();
                    if (overlap.Any())
                    {
                        LogFatal(
                            $"{_correlationIdManager.CorrelationId} - Duplicate Period IDs were found in response: {string.Join(',', overlap)}",
                            new InvalidOperationException("The instance of entity type 'Period' cannot be tracked because another instance with the same key value for {'PeriodId'} is already being tracked.")
                        );
                        return -1;
                    }

                    PeriodIdsList.AddRange(currentIds);

                    // Create a new, disposable DbContext and add all workers.
                    using (var contextWrapper = DbContextWrapper<AcademicPeriod>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<AcademicPeriod>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(PeriodS_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(PeriodS_FAIL, ex);
                return -1;
            }
        }

        public async Task<int> GetPeriodDetailsAsync(AcademicPeriodDetailsRequestOptions options, DbContext dbContext, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<AcademicPeriodDetail>(dbContext, AcademicPeriodDetail.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                do
                {
                    var response = await (string.IsNullOrEmpty(nextPage)
                        ? _httpService.GetPeriodDetailsAsync(options)
                        : _httpService.GetPeriodDetailsFromUrlAsync(nextPage));

                    var currentRecords = response?.Data?.Count() ?? 0;
                    recordsProcessed += currentRecords;
                    if (currentRecords == 0)
                    {
                        break;
                    }

                    using (var contextWrapper = DbContextWrapper<AcademicPeriodDetail>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<AcademicPeriodDetail>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }
                    callback?.Invoke();

                    nextPage = response.Links?.Next;
                }
                while (!string.IsNullOrEmpty(nextPage));

                LogInformation(PERIODDETAIL_SUCCESS);
                return recordsProcessed;

            }
            catch (Exception ex)
            {
                LogFatal(PERIODDETAIL_FAIL, ex);
                return -1;
            }
        }
    }
}
