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
    public interface IAcademicSectionsService
    {
        /// <summary>
        /// Gets <see cref="Student"/> results from the Mulesoft API and saves them to a database using the specified <see cref="DbContext"/> instance,
        /// invoking the optional callback <see cref="Action"/> after saving each page.
        /// </summary>
        /// <param name="options">A <see cref="StudentRequestOptions"/> instance containing the paging and processing instructions for the results.</param>
        /// <param name="dbContext">A <see cref="DbContext"/> instance through which database operations will be performed.</param>
        /// <param name="callback">An optional <see cref="Action"/> delegate to be executed after each page of results is saved.</param>
        /// <returns>An <see cref="int"/> value containing the total number of records processed.</returns>
        Task<int> GetSectionsAsync(AcademicSectionsRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class AcademicSectionsService : BaseService<IAcademicSectionsService>, IAcademicSectionsService
    {
        public const string SectionS_FAIL = "Failed to get Sections from Mulesoft";
        public const string SectionS_SUCCESS = "Successfully Sections from Mulesoft";

        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly IAcademicSectionsHttpService _httpService;

        public AcademicSectionsService(ILoggerWrapper<IAcademicSectionsService> logger, IAcademicSectionsHttpService httpService, ICorrelationIdManager correlationIdManager)
            : base(logger)
        {
            _correlationIdManager = correlationIdManager;
            _httpService = httpService;
        }

        public async Task<int> GetSectionsAsync(AcademicSectionsRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var SectionIdsList = new List<string>();
            try
            {
                await InitializeDatabaseSchemaAsync<AcademicSection>(dbContext, AcademicSection.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                AcademicSectionsResponse response;
                do
                {
                    // Fetch the next page of results.
                    response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetSectionsAsync(options) : _httpService.GetSectionsFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }

                    var currentIds = response.Data.Select(s => s.CourseSectionId);
                    // Find duplicates within the same page.
                    var duplicates = response.Data.GroupBy(s => s.CourseSectionId).Where(g => g.Count() > 1).Select(g => g.Key);
                    if (duplicates.Any())
                    {
                        LogFatal(
                            $"{_correlationIdManager.CorrelationId} - Duplicate Section IDs were found in response: {string.Join(',', duplicates)}",
                            new InvalidOperationException("The instance of entity type 'Section' cannot be tracked because another instance with the same key value for {'SectionId'} is already being tracked.")
                        );
                        return -1;
                    }

                    // Find duplicates within the scope of the method.
                    var overlap = SectionIdsList.Intersect(currentIds).ToList();
                    if (overlap.Any())
                    {
                        LogFatal(
                            $"{_correlationIdManager.CorrelationId} - Duplicate Section IDs were found in response: {string.Join(',', overlap)}",
                            new InvalidOperationException("The instance of entity type 'Section' cannot be tracked because another instance with the same key value for {'SectionId'} is already being tracked.")
                        );
                        return -1;
                    }

                    SectionIdsList.AddRange(currentIds);

                    // Create a new, disposable DbContext and add all workers.
                    using (var contextWrapper = DbContextWrapper<AcademicSection>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<AcademicSection>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(SectionS_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(SectionS_FAIL, ex);
                return -1;
            }
        }
    }
}
