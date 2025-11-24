using persidstocardprod.Data;
using Microsoft.EntityFrameworkCore;
using persidstocardprod.Models;
using persidstocardprod.Options;
using Microsoft.Extensions.Options;

namespace persidstocardprod.Services
{
    /// <summary>
    /// service to replicate IDA name from IDA registry to BadgeMaster
    /// </summary>
    public class IdtWorkdayWorkerCoreStageService : IIdtWorkdayWorkerCoreStageService
    {
        private readonly BadgeMasterContext _badgeMasterContext;
        private readonly IDARegistryContext _idaRegistryContext;
        private readonly DRATaskOptions _dRATaskOptions;


        public IdtWorkdayWorkerCoreStageService(
            BadgeMasterContext badgeMasterContext,
            IDARegistryContext idaRegistryContext,
            IOptions<DRATaskOptions> dRATaskOptions
            )
        {
            _badgeMasterContext = badgeMasterContext;
            _idaRegistryContext = idaRegistryContext;
            _dRATaskOptions = dRATaskOptions.Value;
        }


        /// <summary>
        /// replicate a badgemaster row
        /// </summary>
        /// <param name="cardId"></param>
        public async Task<List<CustomEmailWarningMessageModel>> ReplicateIdtWorkdayWorkerCoreStageAsync()
        {
            int count = 0;

            // target 
            var badgeMasterContext = _badgeMasterContext.NewContext();
            await badgeMasterContext.Database.OpenConnectionAsync();
            try
            {
                // truncate target table
                await badgeMasterContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.bgt_idt_workday_worker_core_stage");

                // retrieve each row from source and insert into target
                await foreach (var IdtWorkdayWorkerCoreStage in RetrieveIdtWorkdayWorkerCoreStageAsync())
                {   // add to context and save
                    await badgeMasterContext.AddAsync(IdtWorkdayWorkerCoreStage);
                    count++;
                    if (count % _dRATaskOptions.OutputBatchSize == 0)
                    {
                        await badgeMasterContext.SaveChangesAsync();
                        await badgeMasterContext.Database.CloseConnectionAsync();
                        await badgeMasterContext.DisposeAsync();
                        badgeMasterContext = _badgeMasterContext.NewContext();
                        await badgeMasterContext.Database.OpenConnectionAsync();
                    }
                }
                await badgeMasterContext.SaveChangesAsync();

            }
            finally
            {
                await badgeMasterContext.Database.CloseConnectionAsync();
                await badgeMasterContext.DisposeAsync();
            }

            // validate
            return new List<CustomEmailWarningMessageModel>();

        }

        /// <summary>
        /// retrieve IDA UID Name 
        /// </summary>
        /// <returns></returns>
        private async IAsyncEnumerable<IdtWorkdayWorkerCoreStage> RetrieveIdtWorkdayWorkerCoreStageAsync()
        {
            var idaRegistryContext = _idaRegistryContext.NewContext();
            await idaRegistryContext.Database.OpenConnectionAsync();
            try
            {

                var continuePaging = true;
                var lastWorkerId = string.Empty;
                while (continuePaging)
                {
                    var query = idaRegistryContext.IdtWorkdayWorkerCoreStage
                        .FromSqlRaw<IdtWorkdayWorkerCoreStage>(
                            string.Format(
                            @"select TOP {0} * 
                                from dbo.idt_workday_worker_core_stage WITH (NOLOCK)
                                where Worker_Id > '{1}'
                                order by Worker_Id",
                            _dRATaskOptions.InputBatchSize,
                            lastWorkerId)
                        )   
                    .AsNoTracking();

                    // yield return each result for processing
                    var count = 0;
                    foreach (var result in query)
                    {
                        count++;
                        lastWorkerId = result.Worker_Id;
                        yield return result;
                    }
                    // continue if we *might* have more
                    continuePaging = (count >= _dRATaskOptions.InputBatchSize);
                }
            }
            finally
            {
                await idaRegistryContext.Database.CloseConnectionAsync();
                await idaRegistryContext.DisposeAsync();
            }

        }

        
    }
}
