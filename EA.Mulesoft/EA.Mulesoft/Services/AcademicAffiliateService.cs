using System;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft
{
    public interface IAcademicAffiliateService
    {
        Task<AcademicAffiliatesResponse> GetAcademicAffiliatesAsync();

        /// <summary>
        /// Gets <see cref="AcademicAffiliate"/> results from the Mulesoft API and saves them to a database using the specified <see cref="DbContext"/> instance,
        /// invoking the optional callback <see cref="Action"/> after saving each page.
        /// </summary>
        /// <param name="options">A <see cref="AcademicAffiliateRequestOptions"/> instance containing the paging and processing instructions for the results.</param>
        /// <param name="dbContext">A <see cref="DbContext"/> instance through which database operations will be performed.</param>
        /// <param name="callback">An optional <see cref="Action"/> delegate to be executed after each page of results is saved.</param>
        /// <returns>An <see cref="int"/> value containing the total number of records processed.</returns>
        Task<int> GetAcademicAffiliatesAsync(DbContext dbContext, Action callback = null);
    }

    public sealed class AcademicAffiliateService
        : BaseService<IAcademicAffiliateService>, IAcademicAffiliateService
    {
        public const string AFFILIATE_FAIL = "Failed to get AcademicAffiliate Information";
        public const string AFFILIATE_SUCCESS = "Successfully fetched information from Mulesoft";

        private readonly IAcademicAffiliateHttpService _requestFactory;

        public AcademicAffiliateService(ILoggerWrapper<IAcademicAffiliateService> logger, IAcademicAffiliateHttpService academicAffiliateHttpService)
            : base(logger)
        {
            _requestFactory = academicAffiliateHttpService;
        }

        public async Task<AcademicAffiliatesResponse> GetAcademicAffiliatesAsync()
        {
            try
            {
                var response = await _requestFactory.GetAllAcademicAffiliatesAsync();

                LogInformation(AFFILIATE_SUCCESS);

                return response;
            }
            catch (Exception e)
            {
                LogFatal(AFFILIATE_FAIL, e);
                return null;
            }
        }

        /// <inheritdoc />
        public async Task<int> GetAcademicAffiliatesAsync(DbContext dbContext, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<AcademicAffiliate>(dbContext, AcademicAffiliate.SCHEMA);

                var recordsProcessed = 0;

                var response = await _requestFactory.GetAllAcademicAffiliatesAsync();

                if (response.Errors != null && response.Errors.Any())
                {
                    foreach (var e in response.Errors)
                    {
                        LogInformation($"{e.Title}/{e.Status}:{e.Detail}");
                    }
                }
                else
                {
                    using (var contextWrapper = DbContextWrapper<AcademicAffiliate>.GetTransientDbContext(dbContext))
                    {
                        // can we intercept null worker_id and supply it with GUID value

                        foreach (var responseWorker in response.Data)
                        {
                            if (responseWorker.WorkerId == null)
                            {
                                responseWorker.WorkerId = Guid.NewGuid().ToString();
                            }
                        }

                        await contextWrapper.Set<AcademicAffiliate>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    recordsProcessed += response.Data.Count();

                    // If provided, invoke the callback method.
                    callback?.Invoke();
                }

                LogInformation(AFFILIATE_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(AFFILIATE_FAIL, ex);
                return -1;
            }
        }
    }
}
