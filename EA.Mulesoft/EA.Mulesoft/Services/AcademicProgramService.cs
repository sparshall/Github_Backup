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
    public interface IAcademicProgramService
    {
        Task<int> GetAcademicProgramsAsync(DbContext dbContext, AcademicProgramRequestOptions options = null, Action callback = null);

        Task<int> GetAcademicProgramDetailsAsync(DbContext dbContext, AcademicProgramDetailRequestOptions options, Action callback = null);
    }
    public class AcademicProgramService : BaseService<IAcademicProgramService>, IAcademicProgramService
    {
        public const string PROGRAM_FAIL = "Failed to get academic programs from Mulesoft";
        public const string PROGRAM_SUCCESS = "Successfully fetched academic programs from Mulesoft";
        public const string PROGRAM_DETAILS_FAIL = "Failed to get academic program details from Mulesoft";
        public const string PROGRAM_DETAILS_SUCCESS = "Successfully fetched academic program details from Mulesoft";

        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly IAcademicProgramHttpService _httpService;

        public AcademicProgramService(ILoggerWrapper<IAcademicProgramService> logger, IAcademicProgramHttpService httpService, ICorrelationIdManager correlationIdManager)
            : base(logger) 
        {
            _correlationIdManager = correlationIdManager;
            _httpService = httpService;
        }

        public async Task<int> GetAcademicProgramsAsync(DbContext dbContext, AcademicProgramRequestOptions options = null, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<AcademicProgram>(dbContext, AcademicProgram.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                do
                {
                    var response = await (string.IsNullOrEmpty(nextPage)
                        ? options == null
                        ? _httpService.GetAcademicProgramsAsync()
                        : _httpService.GetAcademicProgramsAsync(options)
                        : _httpService.GetAcademicProgramsFromUrlAsync(nextPage));

                    var currentRecords = response?.Data?.Count() ?? 0;
                    recordsProcessed += currentRecords;
                    if (currentRecords == 0)
                    {
                        break;
                    }

                    using (var contextWrapper = DbContextWrapper<AcademicProgram>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<AcademicProgram>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }
                    callback?.Invoke();

                    nextPage = response.Links?.Next;
                }
                while (!string.IsNullOrEmpty(nextPage));

                LogInformation(PROGRAM_SUCCESS);
                return recordsProcessed;

            }
            catch (Exception ex) 
            {
                LogFatal(PROGRAM_FAIL, ex);
                return -1;
            }
        }
        public async Task<int> GetAcademicProgramDetailsAsync(DbContext dbContext, AcademicProgramDetailRequestOptions options, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<AcademicProgramDetail>(dbContext, AcademicProgramDetail.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                do
                {
                    var response = await(string.IsNullOrEmpty(nextPage)
                        ? _httpService.GetAcademicProgramDetailsAsync(options)
                        : _httpService.GetAcademicProgramDetailsFromUrlAsync(nextPage));

                    var currentRecords = response?.Data?.Count() ?? 0;
                    recordsProcessed += currentRecords;
                    if (currentRecords == 0)
                    {
                        break;
                    }

                    using (var contextWrapper = DbContextWrapper<AcademicProgramDetail>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<AcademicProgramDetail>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }
                    callback?.Invoke();

                    nextPage = response.Links?.Next;
                }
                while (!string.IsNullOrEmpty(nextPage));

                LogInformation(PROGRAM_DETAILS_SUCCESS);
                return recordsProcessed;

            }
            catch (Exception ex)
            {
                LogFatal(PROGRAM_DETAILS_FAIL, ex);
                return -1;
            }
        }
    }
}
