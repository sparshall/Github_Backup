using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Workers;
using EA.Mulesoft.Wrappers;
using Microsoft.EntityFrameworkCore;


namespace EA.Mulesoft
{
    public interface IWorkerService
    {
        IList<Worker> RemoveDuplicateWorkers(IList<string> workerIdList, WorkersResponse workers);
        Task<IList<WorkerIdListItem>> GetWorkerIdsAsync(WorkerIdsRequestOptions options);

        Task<WorkersResponse> GetWorkersAsync(WorkerRequestOptions options);

        /// <summary>
        /// Gets <see cref="Worker"/> results from the Mulesoft API and saves them to a database using the specified <see cref="DbContext"/> instance,
        /// invoking the optional callback <see cref="Action"/> after saving each page.
        /// </summary>
        /// <param name="options">A <see cref="WorkerRequestOptions"/> instance containing the paging and processing instructions for the results.</param>
        /// <param name="dbContext">A <see cref="DbContext"/> instance through which database operations will be performed.</param>
        /// <param name="callback">An optional <see cref="Action"/> delegate to be executed after each page of results is saved.</param>
        /// <returns>An <see cref="int"/> value containing the total number of records processed.</returns>
        Task<int> GetWorkersAsync(WorkerRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema=true);
        Task<int> GetFutureWorkersAsync(WorkerRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema=true);

    }

    public sealed class WorkerService
        : BaseService<IWorkerService>, IWorkerService
    {
        public const string MULTIPLE_WORKERID_FAIL = "Failed to get Worker IDs from Mulesoft";
        public const string MULTIPLE_WORKERID_SUCCESS = "Successfully fetched Worker IDs from Mulesoft";
        public const string MULTIPLE_WORKER_FAIL = "Failed to get Workers from Mulesoft";
        public const string MULTIPLE_WORKER_SUCCESS = "Successfully fetched Workers from Mulesoft";

        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly IMulesoftConfigurationProvider _configurationProvider;
        private readonly IWorkerHttpService _httpService;

        public WorkerService(ILoggerWrapper<IWorkerService> logger, IWorkerHttpService httpService, ICorrelationIdManager correlationIdManager, IMulesoftConfigurationProvider configurationProvider)
            : base(logger)
        {
            _configurationProvider = configurationProvider;
            _correlationIdManager = correlationIdManager;
            _httpService = httpService;
        }

        public async Task<IList<WorkerIdListItem>> GetWorkerIdsAsync(WorkerIdsRequestOptions options)
        {
            IList<WorkerIdListItem> workerIdList = new List<WorkerIdListItem>();
            try
            {
                string nextPage = null;
                WorkerIdsResponse response;
                do
                {
                    response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetAllWorkerIdsAsync(options) : _httpService.GetWorkerIdsFromUrlAsync(nextPage));
                    if (response?.Data?.Any() == false)
                    {
                        break;
                    }

                    workerIdList.AddRange(response.Data);

                    nextPage = response.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(MULTIPLE_WORKERID_SUCCESS);

                return workerIdList;
            }
            catch (Exception ex)
            {
                LogFatal(MULTIPLE_WORKERID_FAIL, ex);
                return null;
            }
        }

        public async Task<WorkersResponse> GetWorkersAsync(WorkerRequestOptions options)
        {
            try
            {
                var response = await _httpService.GetAllWorkersAsync(options);

                LogInformation(MULTIPLE_WORKER_SUCCESS);

                return response;
            }
            catch (Exception e)
            {
                LogFatal(MULTIPLE_WORKER_FAIL, e);
                return null;
            }
        }

        /// <inheritdoc />
        /// <inheritdoc />
        public async Task<int> GetWorkersAsync(WorkerRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema = true)
        {
            // EA-7229: If a list of IDs is supplied, paging is very different. Use this list-specific method instead.
            if (options.IDs?.Any() == true)
            {
                return await GetWorkersFromIdListAsync(options, dbContext, callback, resetSchema);
            }

            IList<string> workerIdList = new List<string>();
            try
            {
                if (resetSchema)
                {
                    await InitializeDatabaseSchemaAsync<Worker>(dbContext, Worker.SCHEMA);
                }

                var recordsProcessed = 0;

                string nextPage = null;
                do
                {
                    // Fetch the next page of results.
                    var response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetAllWorkersAsync(options) : _httpService.GetWorkersFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }

                    var distinctList = RemoveDuplicateWorkers(workerIdList, response);

                    workerIdList.AddRange(distinctList.Select(t => t.WorkerId).ToArray());

                    // Create a new, disposable DbContext and add all workers.
                    using (var contextWrapper = DbContextWrapper<Worker>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<Worker>().AddRangeAsync(distinctList);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(MULTIPLE_WORKER_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(MULTIPLE_WORKER_FAIL, ex);
                return -1;
            }
        }


        public IList<Worker> RemoveDuplicateWorkers(IList<string> workerIdList, WorkersResponse response)
        {

            //build a list of duplicates in this page
            var duplicates = (from w in response.Data
                                   group w by w.WorkerId into grouped
                                   where workerIdList.Contains(grouped.Key) || grouped.Count()>1
                                   select grouped.Key).ToArray();

            //log a duplicate was found in the page
            if (duplicates?.Length > 0)
                LogWarning($"{_correlationIdManager.CorrelationId} - Duplicate Worker IDs were found and removed in response: {string.Join(',', duplicates)}");

            //remove all duplicates
            return (from w in response.Data
                    group w by w.WorkerId into grouped
                    where !workerIdList.Contains(grouped.Key)
                    select grouped.Last()).ToList();
        }

        public async Task<int> GetFutureWorkersAsync(WorkerRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema = true)
        {
            IList<string> workerIdList = new List<string>();
            IList<string> dbWorkers = new List<string>();
            try
            {
                if (resetSchema)
                {
                    await InitializeDatabaseSchemaAsync<Worker>(dbContext, Worker.SCHEMA);
                }
                // Get all WorkerIds from database
                using (var contextWrapper = DbContextWrapper<Worker>.GetTransientDbContext(dbContext))
                {
                    var workersInDb = contextWrapper.Set<Worker>().ToList();
                    dbWorkers.AddRange(workersInDb.Select(t => t.WorkerId).ToList());
                }
                var recordsProcessed = 0;
                workerIdList = dbWorkers;
                string nextPage = null;
                do
                {
                    // Fetch the next page of results.
                    var response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetAllWorkersAsync(options) : _httpService.GetWorkersFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }
                    //Arbitrarily remove duplicates by taking the first one
                    //Could consider grouping both by WorkerId and UniversalId
                    var responseIds = response.Data.Select(t => t.WorkerId).ToList();

                    //Determine which to delete
                    var deleteThese = responseIds.Intersect(workerIdList).ToList();
                    workerIdList = workerIdList.Where(t => !deleteThese.Contains(t)).ToList();
                    //delete from context
                    using (var contextWrapper = DbContextWrapper<Worker>.GetTransientDbContext(dbContext))
                    {

                        //SectionType.Personal,
                        //SectionType.Employment,
                        //SectionType.Organizations,
                        //SectionType.BenefitEligibility,
                        //SectionType.BenefitEnrollments,
                        //SectionType.Roles,
                        //SectionType.Staffing,
                        //SectionType.Education,
                        //SectionType.Photo,
                        //SectionType.Qualifications,
                        //SectionType.Compensation

                        var deleteTheseList = await contextWrapper.Set<Worker>()
                            .Include(t => t.UserRole)
                            .Include(t => t.Staffing)
                            .Include(t => t.BenefitEnrollment)
                            .Include(t => t.Education)
                            .Include(t => t.Photos)
                            .Include(t => t.Visas)
                            .Include(t => t.Compensation)
                            .Include(t => t.ExternalJobHistory) // [BER] added to resolve https://jira.wustl.edu/browse/EA-12089
                            .Include(t => t.GovernmentIds) // [BER] added to resolve https://jira.wustl.edu/browse/EA-12089
                            .Where(t => deleteThese.Contains(t.WorkerId)).ToListAsync();
                        contextWrapper.Set<Worker>().RemoveRange(deleteTheseList);
#if DEBUG
                        //add a loop thru the deleteTheseList
                        foreach (var deletedId in deleteTheseList)
                        {
                            Console.WriteLine($"{_correlationIdManager.CorrelationId} - Removing Child Record: ,' {deletedId.WorkerId},{deletedId.UserRole?.FirstOrDefault()?.Id}");
                            LogInformation($"{_correlationIdManager.CorrelationId} - Removing Child Record: ,' {deletedId.WorkerId},{deletedId.UserRole?.FirstOrDefault()?.Id}");
                        }
                        if (deleteTheseList.Count > 0)
                            LogInformation($"{_correlationIdManager.CorrelationId} - Removing Child Records: {string.Join(',', deleteTheseList.Count)}");
#endif
                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    //delete from workerIdList
                    var distinctList = RemoveDuplicateWorkers(workerIdList, response);
                    //var currentList = response.Data.GroupBy(t => t.WorkerId).Select(t => t.First()).ToList();

                    var distinctIds = distinctList.Select(w => w.WorkerId).ToList();

                    workerIdList.AddRange(distinctIds);

                    // Create a new, disposable DbContext and add all workers.
                    using (var contextWrapper = DbContextWrapper<Worker>.GetTransientDbContext(dbContext))
                    {
                        //await contextWrapper.Set<Worker>().AddRangeAsync(currentList.Where(t => !dbWorkers.Contains(t.WorkerId)));
                        await contextWrapper.Set<Worker>().AddRangeAsync(distinctList);
                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(MULTIPLE_WORKER_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(MULTIPLE_WORKER_FAIL, ex);
                return -1;
            }
        }
        /// <summary>
        /// Fetches all worker record for every universal ID or worker ID in the <see cref="WorkerRequestOptions.IDs"/> collection.
        /// </summary>
        /// <param name="options">A <see cref="WorkerRequestOptions"/> instance containing the paging and processing instructions for the results.</param>
        /// <param name="dbContext">A <see cref="DbContext"/> instance through which database operations will be performed.</param>
        /// <param name="callback">An optional <see cref="Action"/> delegate to be executed after each page of results is saved.</param>
        /// <returns>An <see cref="int"/> value containing the total number of records processed.</returns>
        /// <remarks>
        /// Because a list of IDs could overflow a URL query string, and because paging with a list of IDs is so different from a normal
        /// API call that receives a "next" url, this method is a switch based on the existence of a list of IDs in the <paramref name="options"/>
        /// instance that needs to be "chunked" in <see cref="Configuration.MulesoftOptions.QueryStringListSize"/> number of items each call.
        /// </remarks>
        
        private async Task<int> GetWorkersFromIdListAsync(WorkerRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema=true)
        {
            try
            {
                if (resetSchema)
                {
                    await InitializeDatabaseSchemaAsync<Worker>(dbContext, Worker.SCHEMA);
                }


                var pageSize = _configurationProvider.GetConfiguredMulesoftOptions()?.QueryStringListSize ?? 500;

                // All of these ID list calls are individual, page 1 calls that DO NOT use the bulk endpoint. Force the options to reflect that.
                options.Count = pageSize;
                options.Page = 1;
                options.UseBulkEndPoint = false;

                var lastRequestTime = DateTime.MinValue;
                var recordsProcessed = 0;
                // Ensure a final, partial chunk of IDs gets processed as the last page.
                var lastPage = Math.Ceiling(decimal.Divide(options.IDs.Count(), pageSize));
                for (var currentPage = 0; currentPage < lastPage; currentPage++)
                {
                    var now = DateTime.Now;
                    if (now.Subtract(lastRequestTime).TotalSeconds < 1)
                    {
                        /**
                         * Avoid rate limiting and "quota exceeded" errors by slowing subsequent API calls.
                         * Per Brian N., the strictest rate/quota is 10 requests/10 seconds, which means we
                         * should be fine as long as we're not making more than 1 request per second. By
                         * that logic, a 1-second delay between requests will always skirt this issue.
                         */
                        await Task.Delay(TimeSpan.FromSeconds(1));
                    }

                    var response = await _httpService.GetAllWorkersAsync(options, pageSize * currentPage, pageSize);

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }

                    // Queue up the next potential request delay.
                    lastRequestTime = DateTime.Now;

                    // Create a new, disposable DbContext and add all workers.
                    using (var contextWrapper = DbContextWrapper<Worker>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<Worker>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();
                }

                LogInformation(MULTIPLE_WORKER_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(MULTIPLE_WORKER_FAIL, ex);
                return -1;
            }
        }
    }
}
