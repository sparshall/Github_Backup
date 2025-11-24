using persidstocardprod.Data;
using persidstocardprod.Models;
using Microsoft.EntityFrameworkCore;
using persidstocardprod.Options;
using Microsoft.Extensions.Options;

namespace persidstocardprod.Services
{
        /// <summary>
        /// service to replicate IDA SSN from IDA registry to BadgeMaster
        /// </summary>
        public class IdaUidSsnService : IIdaUidSsnService
        {
            private readonly BadgeMasterContext _badgeMasterContext;
            private readonly IDARegistryContext _idaRegistryContext;
            private readonly DRATaskOptions _dRATaskOptions;


        public IdaUidSsnService(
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
        /// <param ssn="cardId"></param>
        public async Task<List<CustomEmailWarningMessageModel>> ReplicateIdaUidSsnAsync()
        {
            int count = 0;

            // target 
            var badgeMasterContext = _badgeMasterContext.NewContext();
            await badgeMasterContext.Database.OpenConnectionAsync();
            try
            {
                // truncate target table
                await badgeMasterContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.bgt_ida_uid_ssn");

                // retrieve each row from source and insert into target
                await foreach (var idaUidSsn in RetrieveIdaUidSsnAsync())
                {   // add to context and save
                    await badgeMasterContext.AddAsync(idaUidSsn);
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
        private async IAsyncEnumerable<IdaUidSsn> RetrieveIdaUidSsnAsync()
        {
            var idaRegistryContext = _idaRegistryContext.NewContext();
            await idaRegistryContext.Database.OpenConnectionAsync();
            try
            {
                var continuePaging = true;
                var lastUssIdNo = -1;
                while (continuePaging)
                {

                    var query = idaRegistryContext.IdaUidSsn
                        .FromSqlRaw<IdaUidSsn>(
                            string.Format(
                                        @"SELECT TOP {0} *
                                                    FROM dbo.ida_uid_ssn WITH (NOLOCK)
                                                WHERE uss_id_no = 
                                            	    ( SELECT MAX( x.uss_id_no ) 
                                            	      FROM dbo.ida_uid_ssn x  WITH (NOLOCK)
                                            	      WHERE x.uss_uid_id_no = ida_uid_ssn.uss_uid_id_no 
                                                        AND x.uss_obsolete = 'N'
                                                    )
												  AND uss_obsolete = 'N'
                                                  AND uss_id_no > {1}
												ORDER by uss_id_no",
                                        _dRATaskOptions.InputBatchSize,
                                        lastUssIdNo))
                        .AsNoTracking();

                    // yield return each result for processing
                    var count = 0;
                    foreach (var result in query)
                    {
                        count++;
                        lastUssIdNo = result.uss_id_no;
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
