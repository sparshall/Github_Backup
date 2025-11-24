using System;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.Services
{
    public interface IAcademicAppointeeService
    {
        Task<int> GetAcademicAppointeesAsync(AcademicAppointeeRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class AcademicAppointeeService : BaseService<IAcademicAppointeeService>, IAcademicAppointeeService
    {
        public const string MULTIPLE_APPOINTEES_FAIL = "Failed to get Academic Appointees from Mulesoft";
        public const string MULTIPLE_APPOINTEES_SUCCESS = "Successfully fetched Academic Appointees from Mulesoft";

        private readonly IAcademicAppointeeHttpService _httpService;

        public AcademicAppointeeService(ILoggerWrapper<IAcademicAppointeeService> logger, IAcademicAppointeeHttpService httpService)
            : base(logger)
        {
            _httpService = httpService;
        }

        public async Task<int> GetAcademicAppointeesAsync(AcademicAppointeeRequestOptions options, DbContext dbContext, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<AcademicAppointee>(dbContext, AcademicAppointee.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                AcademicAppointeesResponse response;
                do
                {
                    // Fetch the next page of results.
                    response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetAcademicAppointeesAsync(options) : _httpService.GetAcademicAppointeesFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }

                    // Create a new, disposable DbContext and add all workers.
                    using (var contextWrapper = DbContextWrapper<AcademicAppointee>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<AcademicAppointee>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(MULTIPLE_APPOINTEES_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(MULTIPLE_APPOINTEES_FAIL, ex);
                return -1;
            }
        }
    }
}
