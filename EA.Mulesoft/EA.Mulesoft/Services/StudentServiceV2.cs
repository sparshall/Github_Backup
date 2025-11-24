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
    public interface IStudentServiceV2
    {
        /// <summary>
        /// Gets <see cref="Student"/> results from the Mulesoft API and saves them to a database using the specified <see cref="DbContext"/> instance,
        /// invoking the optional callback <see cref="Action"/> after saving each page.
        /// </summary>
        /// <param name="options">A <see cref="StudentRequestOptionsV2"/> instance containing the paging and processing instructions for the results.</param>
        /// <param name="dbContext">A <see cref="DbContext"/> instance through which database operations will be performed.</param>
        /// <param name="callback">An optional <see cref="Action"/> delegate to be executed after each page of results is saved.</param>
        /// <returns>An <see cref="int"/> value containing the total number of records processed.</returns>
        Task<int> GetStudentsAsync(StudentRequestOptionsV2 options, DbContext dbContext, Action callback = null, bool ignoreDuplicates = false, bool resetSchema = true);
        Task<int> GetStudentHousingAsync(StudentHousingRequestOptions options, DbContext dbContext, Action callback = null);
        Task<int> GetStudentImigrationAsync(StudentImigrationRequestOptions options, DbContext dbContext, Action callback = null);
    }

    public class StudentServiceV2 : BaseService<IStudentServiceV2>, IStudentServiceV2
    {
        public const string STUDENT_FAIL = "Failed to get Students";
        public const string STUDENT_SUCCESS = "Successfully fetched Students";

        public const string STUDENT_HOUSING_FAIL = "Failed to get Student Housing";
        public const string STUDENT_HOUSING_SUCCESS = "Successfully fetched Student Housing";

        public const string STUDENT_IMMIGRATION_FAIL = "Failed to get Student Immigration";
        public const string STUDENT_IMMIGRATION_SUCCESS = "Successfully fetched Student Immigration";

        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly IStudentHttpServiceV2 _httpService;

        public StudentServiceV2(ILoggerWrapper<IStudentServiceV2> logger, IStudentHttpServiceV2 httpService, ICorrelationIdManager correlationIdManager)
            : base(logger)
        {
            _correlationIdManager = correlationIdManager;
            _httpService = httpService;
        }

        public async Task<int> GetStudentsAsync(StudentRequestOptionsV2 options, DbContext dbContext, Action callback = null, bool ignoreDuplicates = false, bool resetSchema = true)
        {
            var studentIdsList = new List<string>();
            try
            {
                if (resetSchema)
                    await InitializeDatabaseSchemaAsync<StudentV2>(dbContext, StudentV2.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                StudentsResponseV2 response;
                do
                {
                    // Fetch the next page of results.
                    response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetStudentsAsync(options) : _httpService.GetStudentsFromUrlAsync(nextPage));

                    var currentRecords = response?.Data?.Count() ?? 0;
                    //add to the total later after filter
                    if (currentRecords == 0)
                    {
                        break;
                    }

                    var groupedStudents = from s in response.Data group s by s.StudentId;

                    var duplicateIds = groupedStudents.Where(s => studentIdsList.Contains(s.Key) || s.Count() > 1).Select(s => s.Key).Distinct();

                    if (duplicateIds.Any() && !ignoreDuplicates)
                    {
                        LogFatal(
                            $"{_correlationIdManager.CorrelationId} - Duplicate Student IDs were found in response: {string.Join(',', duplicateIds)}",
                            new InvalidOperationException("The instance of entity type 'Student' cannot be tracked because another instance with the same key value for {'StudentId'} is already being tracked.")
                        );
                        return -1;
                    }

                    if (duplicateIds.Any())
                    {
                        LogWarning($"{_correlationIdManager.CorrelationId} - Duplicate Student IDs were found in response: {string.Join(',', duplicateIds)}");

                        response.Data = groupedStudents.Where(g => !studentIdsList.Contains(g.Key)).Select(g => g.Last()).ToList();

                    }

                    recordsProcessed += response.Data.Count();

                    var currentIds = response.Data.Select(s => s.StudentId);

                    studentIdsList.AddRange(currentIds);

                    // Create a new, disposable DbContext and add all workers.
                    using (var contextWrapper = DbContextWrapper<StudentV2>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<StudentV2>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(STUDENT_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(STUDENT_FAIL, ex);
                return -1;
            }
        }

        public async Task<int> GetStudentHousingAsync(StudentHousingRequestOptions options, DbContext dbContext, Action callback = null)
        {
            var studentHousingids = new List<string>();
            try
            {
                await InitializeDatabaseSchemaAsync<HousingAssignments>(dbContext, HousingAssignments.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                StudentHousingResponse response;

                do
                {
                    response = await (string.IsNullOrEmpty(nextPage) ? _httpService.GetStudentHousingAsync(options) : _httpService.GetStudentHousingFromUrlAsync(nextPage));

                    recordsProcessed += response?.Data?.Count() ?? 0;
                    if (recordsProcessed == 0)
                    {
                        break;
                    }
                    var currentIds = response.Data.Select(s => s.StudentHousingId);
                    // Find duplicates within the same page.
                    var duplicates = response.Data.GroupBy(s => s.StudentHousingId).Where(g => g.Count() > 1).Select(g => g.Key);
                    if (duplicates.Any())
                    {
                        LogFatal(
                            $"{_correlationIdManager.CorrelationId} - Duplicate Student IDs were found in response: {string.Join(',', duplicates)}",
                            new InvalidOperationException("The instance of entity type 'Student' cannot be tracked because another instance with the same key value for {'StudentId'} is already being tracked.")
                        );
                        return -1;
                    }
                    // Find duplicates within the scope of the method.
                    var overlap = studentHousingids.Intersect(currentIds).ToList();
                    if (overlap.Any())
                    {
                        LogFatal(
                            $"{_correlationIdManager.CorrelationId} - Duplicate Student IDs were found in response: {string.Join(',', overlap)}",
                            new InvalidOperationException("The instance of entity type 'Student' cannot be tracked because another instance with the same key value for {'StudentId'} is already being tracked.")
                        );
                        return -1;
                    }

                    studentHousingids.AddRange(currentIds);

                    // Create a new, disposable DbContext and add all workers.
                    using (var contextWrapper = DbContextWrapper<HousingAssignments>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<HousingAssignments>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }

                    // If provided, invoke the callback method.
                    callback?.Invoke();

                    // Advance the page number to get the next page of results.
                    nextPage = response.Links?.Next;
                } while (!string.IsNullOrEmpty(nextPage));

                LogInformation(STUDENT_HOUSING_SUCCESS);

                return recordsProcessed;
            }
            catch (Exception ex)
            {
                LogFatal(STUDENT_HOUSING_FAIL, ex); return -1;
            }

        }

        public async Task<int> GetStudentImigrationAsync(StudentImigrationRequestOptions options, DbContext dbContext, Action callback = null)
        {
            try
            {
                await InitializeDatabaseSchemaAsync<StudentImmigration>(dbContext, StudentImmigration.SCHEMA);

                var recordsProcessed = 0;

                string nextPage = null;
                do
                {
                    var response = await (string.IsNullOrEmpty(nextPage)
                        ? _httpService.GetStudentImmigrationAsync(options)
                        : _httpService.GetStudentImmigrationFromUrlAsync(nextPage));

                    var currentRecords = response?.Data?.Count() ?? 0;
                    recordsProcessed += currentRecords;
                    if (currentRecords == 0)
                    {
                        break;
                    }

                    using (var contextWrapper = DbContextWrapper<StudentImmigration>.GetTransientDbContext(dbContext))
                    {
                        await contextWrapper.Set<StudentImmigration>().AddRangeAsync(response.Data);

                        await SaveResultsToDatabaseAsync(contextWrapper);
                    }
                    callback?.Invoke();

                    nextPage = response.Links?.Next;
                }
                while (!string.IsNullOrEmpty(nextPage));

                LogInformation(STUDENT_IMMIGRATION_SUCCESS);
                return recordsProcessed;

            }
            catch (Exception ex)
            {
                LogFatal(STUDENT_IMMIGRATION_FAIL, ex);
                return -1;
            }
        }

    }
}
