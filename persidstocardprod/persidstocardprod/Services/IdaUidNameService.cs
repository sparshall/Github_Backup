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
    public class IdaUidNameService : IIdaUidNameService
    {
        private readonly BadgeMasterContext _badgeMasterContext;
        private readonly IDARegistryContext _idaRegistryContext;
        private readonly DRATaskOptions _dRATaskOptions;


        public IdaUidNameService(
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
        public async Task<List<CustomEmailWarningMessageModel>> ReplicateIdaUidNameAsync()
        {
            int count = 0;

            // target 
            var badgeMasterContext = _badgeMasterContext.NewContext();
            await badgeMasterContext.Database.OpenConnectionAsync();
            try
            {
                // truncate target table
                await badgeMasterContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.bgt_ida_uid_name");

                // retrieve each row from source and insert into target
                await foreach (var idaUidName in RetrieveIdaUidNameAsync())
                {   // add to context and save
                    await badgeMasterContext.AddAsync(idaUidName);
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
        private async IAsyncEnumerable<IdaUidName> RetrieveIdaUidNameAsync()
        {
            var idaRegistryContext = _idaRegistryContext.NewContext();
            await idaRegistryContext.Database.OpenConnectionAsync();
            try
            {
                var continuePaging = true;
                var lastUnIdNo = -1;
                while (continuePaging)
                {
                    var query = idaRegistryContext.IdaUidName
                    .FromSqlRaw<IdaUidName>(
                            string.Format(
                                @"SELECT TOP {0} *
                                                FROM dbo.ida_uid_name WITH (NOLOCK) 
                                               WHERE un_id_no = 
                                            	    ( SELECT MAX( x.un_id_no ) 
                                            	      FROM dbo.ida_uid_name x  WITH (NOLOCK)
                                            	      WHERE x.un_uid_id_no = ida_uid_name.un_uid_id_no  
                                                        AND x.UN_OBSOLETE = 'N'
                                                    )
                                                 AND UN_OBSOLETE = 'N'
                                                 AND un_id_no > {1}
                                            ORDER BY un_id_no",
                                _dRATaskOptions.InputBatchSize,
                                lastUnIdNo))
                    .AsNoTracking();

                    // yield return each result for processing
                    var count = 0;
                    foreach (var result in query)
                    {
                        count++;
                        lastUnIdNo = result.un_id_no;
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