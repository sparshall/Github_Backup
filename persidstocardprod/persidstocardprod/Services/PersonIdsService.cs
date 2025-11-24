using persidstocardprod.Data;
using Microsoft.EntityFrameworkCore;
using persidstocardprod.Models;
using persidstocardprod.Options;
using Microsoft.Extensions.Options;

namespace persidstocardprod.Services
{
    public class PersonIdsService : IPersonIdsService
    {
        private readonly BadgeMasterContext _badgeMasterContext;
        private readonly IDARegistryContext _idaRegistryContext;
        private readonly DRATaskOptions _dRATaskOptions;


        public PersonIdsService(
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
        public async Task<List<CustomEmailWarningMessageModel>> ReplicatePersonIdsAsync()
        {
            int count = 0;

            // target 
            var badgeMasterContext = _badgeMasterContext.NewContext();
            await badgeMasterContext.Database.OpenConnectionAsync();
            try
            {
                // truncate target table
                await badgeMasterContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.bgt_person_ids");

                // retrieve each row from source and insert into target
                await foreach (var personIds in RetrievePersonIdsAsync())
                {   // add to context and save
                    await badgeMasterContext.AddAsync(personIds);
                    count++;
                    if (count % _dRATaskOptions.OutputBatchSize == 0)
                    {
                        await badgeMasterContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.bgt_person_ids ON");
                        await badgeMasterContext.SaveChangesAsync();
                        await badgeMasterContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.bgt_person_ids OFF");
                        await badgeMasterContext.Database.CloseConnectionAsync();
                        await badgeMasterContext.DisposeAsync();
                        badgeMasterContext = _badgeMasterContext.NewContext();
                        await badgeMasterContext.Database.OpenConnectionAsync();
                    }
                }
                await badgeMasterContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.bgt_person_ids ON");
                await badgeMasterContext.SaveChangesAsync();
                await badgeMasterContext.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.bgt_person_ids OFF");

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
        private async IAsyncEnumerable<PersonIds> RetrievePersonIdsAsync()
        {
            var idaRegistryContext = _idaRegistryContext.NewContext();
            await idaRegistryContext.Database.OpenConnectionAsync();
            try
            {
                {
                    var continuePaging = true;
                    var last_aid_id_no = -1;
                    while (continuePaging)
                    {
                        var query = idaRegistryContext.PersonIds
                            .FromSqlRaw<PersonIds>(
                                string.Format(@"SELECT TOP {0}
                                            aid_id_no pid_id_no
                                          , aid_uid_id_no pid_uid
                                          , CASE 
		                                        WHEN aid_id_type = 9 THEN 'BMID'
		                                        WHEN aid_id_type = 23 THEN 'HRID'
		                                        WHEN aid_id_type = 24 THEN 'SISID'
		                                        WHEN aid_id_type = 11 THEN 'ELID'
	                                        END	pid_id_type
                                          , aid_username pid_username
                                          , aid_primary pid_is_primary
                                          , GETDATE() pid_create_dt
                                          FROM dbo.ida_alternative_id WITH (NOLOCK)
                                          WHERE
                                                aid_id_type IN (9,23,11,24)
	                                        AND aid_id_no = (SELECT MAX( x.aid_id_no ) FROM dbo.ida_alternative_id x  WITH (NOLOCK) where x.aid_uid_id_no = ida_alternative_id.aid_uid_id_no and x.aid_id_type = ida_alternative_id.aid_id_type AND x.aid_obsolete = 'N' )
	                                        AND aid_obsolete = 'N' 
                                            AND aid_id_no > {1}
                                          ORDER BY aid_id_no",
                                          _dRATaskOptions.InputBatchSize,
                                          last_aid_id_no
                                          ))
                            .AsNoTracking();

                        // yield return each result for processing
                        var count = 0;
                        foreach (var result in query)
                        {
                            count++;
                            last_aid_id_no = result.pid_id_no;
                            yield return result;
                        }
                        // continue if we *might* have more
                        continuePaging = (count >= _dRATaskOptions.InputBatchSize);
                    }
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
