using wdhrtobmhubpers.Models;
using wdhrtobmhubpers.Options;
using EA.Email;
using Microsoft.Extensions.Options;
using wdhrtobmhubpers.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace wdhrtobmhubpers.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly ICustomEmailObjects<CustomEmailWarningMessageModel> _emailService;
        private readonly IntDbContext _intDbContext;
        private readonly TIntDbContext _tIntDbContext;
        private readonly IMulesoftManager _mulesoftManager;
        private readonly IBulkCopyService<TIntDbContext> _bulkCopyService;
        private readonly List<CustomEmailWarningMessageModel> _customEmailWarningMessages = new();

        public ProcessData(
            IntDbContext intDbContext,
            TIntDbContext tintDbContext,
            IMulesoftManager mulesoftManager,
            IBulkCopyService<TIntDbContext> bulkCopyService,
            ILogger<ProcessData> logger,
            IOptions<DRATaskOptions> dRATaskOptions,
            ICustomEmailObjects<CustomEmailWarningMessageModel> emailService
            )
        {
            _intDbContext = intDbContext;
            _tIntDbContext = tintDbContext;
            _bulkCopyService = bulkCopyService;
            _mulesoftManager = mulesoftManager;
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
            _emailService = emailService;
        }

        /// <summary>
        /// get workers from mulesoft
        /// </summary>
        /// <param name="correlationID"></param>
        /// <returns>count of workers with deltas in the delta range</returns>
        public async Task<int> ExtractAsync(string correlationID)
        {
            try
            {
                // get all workers 
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {correlationID}, Task: Retrieving all workers");
                var workerCount = await _mulesoftManager.GetAllWorkersAsync( correlationID );
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {correlationID}, Task: Retrieved {workerCount} workers");

                // return count
                return workerCount;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {correlationID}, {ex.Message}");
                throw;
            }
        }


        /// <summary>
        /// copy some worker tables from the integration database to the temporary integration database
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>the numbe of workers copy (not rows....WORKERS!)</returns>
        public async Task<int> TransformDataAsync(string correlationID)
        {
            // options for all operations
            var sqlBulkCopyOptions =
                SqlBulkCopyOptions.KeepIdentity |
                SqlBulkCopyOptions.KeepNulls |
                SqlBulkCopyOptions.TableLock |
                SqlBulkCopyOptions.UseInternalTransaction;

            // use this date for all created and effective dates
            // (for correlation and also for FK references in target database)
            var effectiveDate = DateTimeOffset.Now;

            try
            {
                // ensure schema ready
                await recreateSchemaAsync();

                // copy just the few tables we need for our deltas
                var transformToStagedWorkersTask = transformToStagedWorkersAsync();
                var transformToStagedWorkerIdsTask = transformToStagedWorkerIdsAsync();
                var transformToStagedWorkerDemographicsTask = transformToStagedWorkerDemographicsAsync();
                var transformToStagedWorkerProfilesTask = transformToStagedWorkerProfilesAsync();
                var transformToStagedWorkerProfilePositionsTask = transformToStagedWorkerProfilePositionsAsync();
                Task.WaitAll(transformToStagedWorkersTask,
                            transformToStagedWorkerIdsTask,
                            transformToStagedWorkerDemographicsTask,
                            transformToStagedWorkerProfilesTask,
                            transformToStagedWorkerProfilePositionsTask);

                // return number of WORKERS!!!
                return transformToStagedWorkersTask.Result;

                // recreate the schema
                async Task recreateSchemaAsync()
                {
                    // drop the eamworker schema 
                    await _bulkCopyService.DropSchemaAsync(typeof(StagedWorkers));

                    // recreate the eamworker schema
                    await _bulkCopyService.RecreateAllSchemasAsync();
                }

                // staged workers
                async Task<int> transformToStagedWorkersAsync()
                {
                    return await _bulkCopyService.CopyFromSourceToDestinationAsync(
                        typeof(StagedWorkers),
                        sqlBulkCopyOptions,
                        (int pageSizeInRows, int pageOffsetInRows) =>
                            {
                                var connection = new SqlConnection(_intDbContext.Database.GetConnectionString());
                                connection.Open();
                                var command = new SqlCommand()
                                {
                                    Connection = connection,
                                    CommandType = CommandType.Text,
                                    CommandText =
                                            $"SELECT WorkerId," +
                                            $" 0 as IsObsolete," +
                                            $" '{effectiveDate}' as CreatedDate" +
                                            $" FROM [eamworker].[Workers] WITH (NOLOCK)" +
                                            $" ORDER BY WorkerId" +
                                            $" OFFSET {pageOffsetInRows} ROWS" +
                                            $" FETCH NEXT {pageSizeInRows} ROWS ONLY",
                                };
                                return command.ExecuteReader(CommandBehavior.CloseConnection);
                            }
                        );
                }

                // staged worker ids
                async Task<int> transformToStagedWorkerIdsAsync()
                {
                    return await _bulkCopyService.CopyFromSourceToDestinationAsync(
                        typeof(StagedWorkerIds),
                        sqlBulkCopyOptions,
                        (int pageSizeInRows, int pageOffsetInRows) =>
                        {
                            var connection = new SqlConnection(_intDbContext.Database.GetConnectionString());
                            connection.Open();
                            var command = new SqlCommand()
                            {
                                Connection = connection,
                                CommandType = CommandType.Text,
                                CommandText =
                                    $"SELECT [WorkerId] " +
                                    $" ,'{effectiveDate}' as [EffectiveDate]" +
                                    $" ,'{correlationID}' as [EffectiveReason]" +
                                    $" ,0 as [IsObsolete]" +
                                    $" ,0 as [IsOverride]" +
                                    $" ,[UniversalId]" +
                                    $" FROM[eamworker].[Workers] WITH(NOLOCK)" +
                                    $" ORDER BY WorkerId" +
                                    $" OFFSET {pageOffsetInRows} ROWS" +
                                    $" FETCH NEXT {pageSizeInRows} ROWS ONLY"
                            };
                            return command.ExecuteReader(CommandBehavior.CloseConnection);
                        }
                        );
                }


                // staged worker demographics
                async Task<int> transformToStagedWorkerDemographicsAsync()
                {
                    return await _bulkCopyService.CopyFromSourceToDestinationAsync(
                        typeof(StagedWorkerDemographics),
                        sqlBulkCopyOptions,
                        (int pageSizeInRows, int pageOffsetInRows) =>
                        {
                            var connection = new SqlConnection(_intDbContext.Database.GetConnectionString());
                            connection.Open();
                            var command = new SqlCommand()
                            {
                                Connection = connection,
                                CommandType = CommandType.Text,
                                CommandText =
                                    $" SELECT worker.[WorkerId]" +
                                    $" ,'{effectiveDate}' as [EffectiveDate]" +
                                    $" ,'{correlationID}' as [EffectiveReason]" +
                                    $" ,0 as [IsObsolete]" +
                                    $" ,0 as [IsOverride]" +
                                    $" ,[name].Prefix" +
                                    $" ,[name].FirstName" +
                                    $" ,[name].MiddleName" +
                                    $" ,[name].LastName" +
                                    $" ,[name].Suffix" +
                                    $" ,[name].PreferredPrefix" +
                                    $" ,[name].PreferredFirstName" +
                                    $" ,[name].PreferredMiddleName" +
                                    $" ,[name].PreferredLastName" +
                                    $" ,[name].PreferredSuffix" +
                                    $" ,[email].EmailAddress" +
                                    $" ,[profile].Campus" +
                                    $" FROM [eamworker].[Workers] worker WITH (NOLOCK)" +
                                    $" LEFT OUTER JOIN [eamworker].[Name] [name] WITH (NOLOCK) ON [name].[Id] = [worker].[NameId]" +
                                    $" LEFT OUTER JOIN [eamworker].[Contact] [contact] WITH (NOLOCK) ON [contact].[Id] = [worker].[ContactId] " +
                                    $" LEFT OUTER JOIN [eamworker].[Email] [email] WITH (NOLOCK) ON [email].WorkerContactId = [contact].[Id] AND [email].EmailType = 'WORK' and [email].PrimaryIndicator = 1" +
                                    $" LEFT OUTER JOIN [eamworker].[EmploymentProfile] [profile] WITH (NOLOCK) ON [profile].[Id] = [worker].[EmploymentProfileId]" +
                                    $" ORDER BY WorkerId" +
                                    $" OFFSET {pageOffsetInRows} ROWS" +
                                    $" FETCH NEXT {pageSizeInRows} ROWS ONLY"
                            };
                            return command.ExecuteReader(CommandBehavior.CloseConnection);
                        }
                        );
                }


                // staged worker profiles
                async Task<int> transformToStagedWorkerProfilesAsync()
                {
                    return await _bulkCopyService.CopyFromSourceToDestinationAsync(
                        typeof(StagedWorkerProfile),
                        sqlBulkCopyOptions,
                        (int pageSizeInRows, int pageOffsetInRows) =>
                        {
                            var connection = new SqlConnection(_intDbContext.Database.GetConnectionString());
                            connection.Open();
                            var command = new SqlCommand()
                            {
                                Connection = connection,
                                CommandType = CommandType.Text,
                                CommandText =
                                    $" SELECT worker.[WorkerId]" +
                                    $" ,'{effectiveDate}' as [EffectiveDate]" +
                                    $" ,'{correlationID}' as [EffectiveReason]" +
                                    $" ,0 as [IsObsolete]" +
                                    $" ,0 as [IsOverride]" +
                                    $" ,[profile].[Status]" +
                                    $" ,[profile].[WorkerType]" +
                                    $" ,[profile].[CostCenterHierarchyRollup]" +
                                    $" ,[profile].[WorkerPrimaryPositionType]" +
                                    $" FROM [eamworker].[Workers] worker WITH (NOLOCK)" +
                                    $" JOIN [eamworker].[EmploymentProfile] [profile] WITH (NOLOCK) ON [profile].[Id] = [worker].[EmploymentProfileId]" +
                                    $" ORDER BY WorkerId" +
                                    $" OFFSET {pageOffsetInRows} ROWS" +
                                    $" FETCH NEXT {pageSizeInRows} ROWS ONLY"
                            };
                            return command.ExecuteReader(CommandBehavior.CloseConnection);
                        }
                        );
                }


                // staged worker profile positions
                async Task<int> transformToStagedWorkerProfilePositionsAsync()
                {
                    return await _bulkCopyService.CopyFromSourceToDestinationAsync(
                        typeof(StagedWorkerProfilePosition),
                        sqlBulkCopyOptions,
                        (int pageSizeInRows, int pageOffsetInRows) =>
                        {
                            var connection = new SqlConnection(_intDbContext.Database.GetConnectionString());
                            connection.Open();
                            var command = new SqlCommand()
                            {
                                Connection = connection,
                                CommandType = CommandType.Text,
                                CommandText =
                                    $"SELECT worker.[WorkerId]" +
                                    $" ,'{effectiveDate}' as [EffectiveDate]" +
                                    $" ,[position].[PositionId]" +
                                    $" ,0 as [IsObsolete]" +
                                    $" ,0 as [IsOverride]" +
                                    $" ,[position].[PrimaryJobIndicator]" +
                                    $" ,[position].[EmployeeType]" +
                                    $" ,[position].[JobEffectiveDate]" +
                                    $" ,[position].[JobStatus]" +
                                    $" ,[position].[JobFTE]" +
                                    $" ,[position].[PayGroup]" +
                                    $" ,[position].[DisbursementPlanPeriodStartDate]" +
                                    $" ,[position].[DisbursementPlanPeriodEndDate]" +
                                    $" FROM [eamworker].[Workers] worker WITH (NOLOCK)" +
                                    $" JOIN [eamworker].[EmploymentPosition] [position] WITH (NOLOCK) ON [position].[EmploymentProfileId] = [worker].EmploymentProfileId" +
                                    $" ORDER BY WorkerId, [position].[PositionId]" +
                                    $" OFFSET {pageOffsetInRows} ROWS" +
                                    $" FETCH NEXT {pageSizeInRows} ROWS ONLY"
                            };
                            return command.ExecuteReader(CommandBehavior.CloseConnection);
                        }
                        );
                }


            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {correlationID}, {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// executes delta stored procedure and collects email messages to send
        /// </summary>
        /// <param name="correlationID"></param>
        public async Task WriteDataAsync(string correlationID)
        {
            try
            {
                _customEmailWarningMessages.AddRange(
                    await _tIntDbContext.ExecuteStoredProcedureToGenerateDeltaAsync(correlationID));
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {correlationID}, {ex.Message}");
                throw;
            }
        }


        /// <summary>
        /// send warning emails
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns></returns>
        public async Task<bool> SendWarningEmailAsync(string CorrelationID)
        {
            try
            {
                if (_customEmailWarningMessages.Any())
                    await _emailService.SendCustomListAsync(_customEmailWarningMessages);
                return true;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }
    }
}