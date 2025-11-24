using System;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.Services
{
    public interface IPersonService
    {
        /// <summary>
        /// Gets <see cref="PersonId"/> results from the Mulesoft API and saves them to a database using the specified <see cref="DbContext"/> instance,
        /// invoking the optional callback <see cref="Action"/> after saving each page.
        /// </summary>
        /// <param name="options">A <see cref="PersonIdRequestOptions"/> instance containing the paging and processing instructions for the results.</param>
        /// <param name="dbContext">A <see cref="DbContext"/> instance through which database operations will be performed.</param>
        /// <param name="callback">An optional <see cref="Action"/> delegate to be executed after each page of results is saved.</param>
        /// <returns>An <see cref="int"/> value containing the total number of records processed.</returns>
        Task<int> GetAllPersonIdsAsync(PersonIdRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema = true);

        Task<PersonId> GetPersonIdAsync(string personId, PersonIdType idType = PersonIdType.UniversalId);
    }

    public class PersonService : BaseService<IPersonService>, IPersonService
    {
        public const string PERSON_IDS_FAIL = "Failed to get PersonIds from Mulesoft";
        public const string PERSON_IDS_SUCCESS = "Successfully fetched PersonIds from Mulesoft";

        private readonly IPersonHttpService _httpService;

        public PersonService(IPersonHttpService httpService, ILoggerWrapper<IPersonService> logger)
            : base(logger)
        {
            _httpService = httpService;
        }

        /// <inheritdoc />
        public async Task<int> GetAllPersonIdsAsync(PersonIdRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema = true)
        {
            try
            {
                if (resetSchema)
                    await InitializeDatabaseSchemaAsync<PersonId>(dbContext, PersonId.SCHEMA);

                var response = await _httpService.GetAllPersonIdsAsync(options);
                var recordsProcessed = response?.Data?.Count() ?? 0;

                var currentRecordCount = recordsProcessed;
                while (currentRecordCount > 0)
                {
                    // Create a new, disposable DbContext and add all workers.
                    using (var contextWrapper = DbContextWrapper<PersonId>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<PersonId>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    if (currentRecordCount < options.Count)
                    {
                        // Because paging is crazy, we'll just exit when the current page's record count is less than the page size.
                        break;
                    }

                    options.Page += 1;
                    response = await _httpService.GetAllPersonIdsAsync(options);

                    currentRecordCount = response?.Data?.Count() ?? 0;

                    recordsProcessed += currentRecordCount;
                }

                LogInformation(PERSON_IDS_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(PERSON_IDS_FAIL, ex);
                return -1;
            }
        }

        public async Task<PersonId> GetPersonIdAsync(string personId, PersonIdType idType = PersonIdType.UniversalId)
        {
            return await _httpService.GetPersonIdAsync(personId, idType);
        }
    }
}
