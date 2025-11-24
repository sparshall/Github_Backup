using System;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Financial;
using EA.Mulesoft.Models.Domain.FinancialGrants;
using EA.Mulesoft.Models.Domain.FinancialProjects;
using EA.Mulesoft.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.Services
{
    public interface IFinancialService
    {
        Task<int> GetGiftsAsync(GiftsRequestOptions options, DbContext dbContext, Action callback = null);

        Task<int> GetIsdOutboundAsync(IsdOutboundRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema = true);

        Task<int> GetJournalsAsync(JournalRequestOptions options, DbContext dbContext, Action callback = null);

        Task<int> GetISPsAsync(ISPRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema = true);

        Task<IsdInboundResponse> PostIsdInboundAsync(InternalServiceDeliveryInbound value);
        Task<int> GetGrantsAsync(GrantRequestOptions options, DbContext dbContext, Action callback = null);
        Task<int> GetProjectsAsync(ProjectRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class FinancialService
        : BaseService<IFinancialService>, IFinancialService
    {
        public const string GIFTS_FAIL = "Failed to get gifts from Mulesoft";
        public const string GIFTS_SUCCESS = "Successfully fetched gifts from Mulesoft";
        public const string ISDOUT_FAIL = "Failed to get ISD outbound from Mulesoft";
        public const string ISDOUT_SUCCESS = "Successfully fetched ISD outbound from Mulesoft";
        public const string JOURNAL_FAIL = "Failed to get Journal information from Mulesoft";
        public const string JOURNAL_SUCCESS = "Successfully fetched Journal information from Mulesoft";
        public const string ISP_SUCCESS = "Successfully fetched ISP information from Mulesoft";
        public const string ISP_FAIL = "Failed to get ISP information from Mulesoft";
        public const string GRANT_FAIL = "Failed to get grants from Mulesoft";
        public const string GRANT_SUCCESS = "Successfully fetched grants from Mulesoft";
        public const string PROJECT_FAIL = "Failed to get projects from Mulesoft";
        public const string PROJECT_SUCCESS = "Successfully fetched projects from Mulesoft";

        private readonly IFinancialHttpService _httpService;

        public FinancialService(ILoggerWrapper<IFinancialService> logger, IFinancialHttpService httpService)
            : base(logger)
        {
            _httpService = httpService;
        }

        public async Task<int> GetGiftsAsync(GiftsRequestOptions options, DbContext dbContext, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<Gift>(dbContext, Gift.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                GiftsResponse response;
                do
                {
                    // Fetch the next page of results.
                    response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetGiftsAsync(options) : _httpService.GetGiftsFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }

                    using (var contextWrapper = DbContextWrapper<Gift>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<Gift>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response?.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(GIFTS_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(GIFTS_FAIL, ex);
                return -1;
            }
        }

        public async Task<int> GetIsdOutboundAsync(IsdOutboundRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema = true)
        {
            try
            {
                if (resetSchema)
                {
                    await InitializeDatabaseSchemaAsync<InternalServiceDeliveryOutbound>(dbContext, InternalServiceDeliveryOutbound.SCHEMA);
                }

                var recordsProcessed = 0;

                string nextPage = null;
                IsdOutboundResponse response;
                do
                {
                    // Fetch the next page of results.
                    response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetIsdOutboundAsync(options) : _httpService.GetIsdOutboundFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }

                    using (var contextWrapper = DbContextWrapper<InternalServiceDeliveryOutbound>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<InternalServiceDeliveryOutbound>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response?.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(ISDOUT_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(ISDOUT_FAIL, ex);
                return -1;
            }
        }

        public async Task<int> GetISPsAsync(ISPRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema = true)
        {
            try
            {
                if (resetSchema)
                {
                    await InitializeDatabaseSchemaAsync<ISP>(dbContext, ISP.SCHEMA);
                }

                var recordsProcessed = 0;

                string nextPage = null;
                ISPResponse response;

                do
                {
                    // Fetch the next page of results.
                    response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetAllISPsAsync(options) : _httpService.GetISPsFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }

                    // Create a new, disposable DbContext and add all ISPs.
                    using (var contextWrapper = DbContextWrapper<ISP>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<ISP>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;

                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(ISP_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(ISP_FAIL, ex);
                return -1;
            }
        }

        public async Task<int> GetJournalsAsync(JournalRequestOptions options, DbContext dbContext, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<Journal>(dbContext, Journal.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                JournalResponse response;
                do
                {
                    // Fetch the next page of results.
                    response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetAllJournalsAsync(options) : _httpService.GetJournalsFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }

                    // Create a new, disposable DbContext and add all workers.
                    using (var contextWrapper = DbContextWrapper<Journal>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<Journal>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(JOURNAL_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(JOURNAL_FAIL, ex);
                return -1;
            }
        }

        public async Task<IsdInboundResponse> PostIsdInboundAsync(InternalServiceDeliveryInbound value)
        {
            var response = await _httpService.PostIsdInboundAsync(value);

            return response;
        }

        public async Task<int> GetGrantsAsync(GrantRequestOptions options, DbContext dbContext, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<Grant>(dbContext, Grant.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                GrantsResponse response;
                do
                {
                    // Fetch the next page of results.
                    response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetGrantsAsync(options) : _httpService.GetGrantsFromUrlAsync(nextPage));

                    var count = response?.Data?.Count ?? 0;
                    recordsProcessed += count;
                    if (count == 0)
                    {
                        break;
                    }

                    // Create a new, disposable DbContext and add all workers.
                    using (var contextWrapper = DbContextWrapper<Grant>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<Grant>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(GRANT_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(GRANT_FAIL, ex);
                return -1;
            }
        }

        public async Task<int> GetProjectsAsync(ProjectRequestOptions options, DbContext dbContext, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<Project>(dbContext, Project.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                ProjectsResponse response;
                do
                {
                    // Fetch the next page of results.
                    response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetProjectsAsync(options) : _httpService.GetProjectsFromUrlAsync(nextPage));

                    var count = response?.Data?.Count ?? 0;
                    recordsProcessed += count;
                    if (count == 0)
                    {
                        break;
                    }

                    // Create a new, disposable DbContext and add all workers.
                    using (var contextWrapper = DbContextWrapper<Project>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<Project>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(PROJECT_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(PROJECT_FAIL, ex);
                return -1;
            }
        }
    }
}
