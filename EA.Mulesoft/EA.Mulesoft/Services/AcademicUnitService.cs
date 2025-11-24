using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.Services
{
    public interface IAcademicUnitService
    {
        /// <summary>
        /// Gets <see cref="AcademicUnit"/> results from the Mulesoft API and saves them to a database using the specified <see cref="DbContext"/> instance,
        /// invoking the optional callback <see cref="Action"/> after saving each page.
        /// </summary>
        /// <param name="options">A <see cref="AcademicUnitRequestOptions"/> instance containing the paging and processing instructions for the results.</param>
        /// <param name="dbContext">A <see cref="DbContext"/> instance through which database operations will be performed.</param>
        /// <param name="callback">An optional <see cref="Action"/> delegate to be executed after each page of results is saved.</param>
        /// <returns>An <see cref="int"/> value containing the total number of records processed.</returns>
        Task<int> GetAcademicUnitsAsync(AcademicUnitRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class AcademicUnitService : BaseService<IAcademicUnitService>, IAcademicUnitService
    {
        public const string MULTIPLE_ACADEMIC_UNIT_FAIL = "Failed to get Academic Units from Mulesoft";
        public const string MULTIPLE_ACADEMIC_UNIT_SUCCESS = "Successfully fetched Academic Units from Mulesoft";

        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly IAcademicUnitHttpService _httpService;

        public AcademicUnitService(ILoggerWrapper<IAcademicUnitService> logger, IAcademicUnitHttpService httpService, ICorrelationIdManager correlationIdManager)
            : base(logger)
        {
            _correlationIdManager = correlationIdManager;
            _httpService = httpService;
        }

        /// <inheritdoc />
        public async Task<int> GetAcademicUnitsAsync(AcademicUnitRequestOptions options, DbContext dbContext, Action callback = null)
        {
            IList<string> organizationIdList = new List<string>();
            try
            {
                await InitializeDatabaseSchemaAsync<AcademicUnit>(dbContext, AcademicUnit.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                AcademicUnitsResponse response;
                do
                {
                    // Fetch the next page of results.
                    response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetAllAcademicUnitsAsync(options) : _httpService.GetAcademicUnitsFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }

                    var currentIds = response.Data.Select(a => a.OrganizationId);
                    // Find duplicates within the same page.
                    var duplicates = response.Data.GroupBy(a => a.OrganizationId).Where(g => g.Count() > 1).Select(g => g.Key);
                    if (duplicates.Any())
                    {
                        LogFatal(
                            $"{_correlationIdManager.CorrelationId} - Duplicate Organization IDs were found in response: {string.Join(',', duplicates)}",
                            new InvalidOperationException(string.Format(EFCORE_DUPLICATE_KEY, nameof(AcademicUnit), nameof(AcademicUnit.OrganizationId)))
                        );
                        return -1;
                    }

                    // Find duplicates within the scope of the method.
                    var overlap = organizationIdList.Intersect(currentIds).ToList();
                    if (overlap.Any())
                    {
                        LogFatal(
                            $"{_correlationIdManager.CorrelationId} - Duplicate Organization IDs were found between pages: {string.Join(',', overlap)}",
                            new InvalidOperationException(string.Format(EFCORE_DUPLICATE_KEY, nameof(AcademicUnit), nameof(AcademicUnit.OrganizationId)))
                        );
                        return -1;
                    }

                    organizationIdList.AddRange(currentIds);

                    using (var contextWrapper = DbContextWrapper<AcademicUnit>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<AcademicUnit>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;
                    options.Page += 1;
                } while (options.Page <= response.Meta.TotalPages);

                LogInformation(MULTIPLE_ACADEMIC_UNIT_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(MULTIPLE_ACADEMIC_UNIT_FAIL, ex);
                return -1;
            }
        }
    }
}
