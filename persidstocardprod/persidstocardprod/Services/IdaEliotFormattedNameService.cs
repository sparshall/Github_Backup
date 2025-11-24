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
    public class IdaEliotFormattedNameService : IIdaEliotFormattedNameService
    {
        private readonly BadgeMasterContext _badgeMasterContext;
        private readonly IDARegistryContext _idaRegistryContext;
        private readonly DRATaskOptions _dRATaskOptions;


        public IdaEliotFormattedNameService(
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
        /// replicate eliot formatted name
        /// </summary>
        /// <param name="cardId"></param>
        public async Task<List<CustomEmailWarningMessageModel>> ReplicateIdaEliotFormattedNameAsync()
        {
            int count = 0;

            // target 
            var badgeMasterContext = _badgeMasterContext.NewContext();
            await badgeMasterContext.Database.OpenConnectionAsync();
            try
            {
                // truncate target table
                await badgeMasterContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.bgt_ida_eliot_formatted_name");

                // retrieve each row from source and insert into target
                await foreach (var idaUidName in RetrieveIdaEliotFormattedNameAsync())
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
        private async IAsyncEnumerable<IdaEliotFormattedName> RetrieveIdaEliotFormattedNameAsync()
        {
            var idaRegistryContext = _idaRegistryContext.NewContext();
            await idaRegistryContext.Database.OpenConnectionAsync();
            try
            {
                var continuePaging = true;
                var rowsFetched = 0;
                while (continuePaging)
                {
                    var query = idaRegistryContext.EliotFormattedNames
                    .FromSqlRaw<IdaEliotFormattedName>(
                            string.Format(
                                @"SELECT DISTINCT
		                            CONVERT(INT,bmreg.entityid) as IdentNo
                                    ,RTRIM(isn.sen_unified_name) as EliotFormattedName
	                            FROM
		                            dbo.ida_alternative_id bm WITH ( NOLOCK )
	                            JOIN
		                            dbo.idav_reg_system_entities_active bmreg WITH (NOEXPAND)
		                            ON bmreg.soridno = 5 /* @BM_SORID */
			                            AND bmreg.entityid = bm.aid_username
			                            AND bm.aid_id_type = 9 /* @BM_IDTYPE */
			                            AND bm.aid_obsolete = 'N'
	                            JOIN
		                            dbo.ida_se_attributes bmattr WITH ( NOLOCK )
		                            ON bmattr.seat_se_id_no = bmreg.seidno
			                            AND bmattr.seat_obsolete = 'N'
			                            AND bmattr.seat_attr_code = 20 /* @BM_ATTR_CardSource */
			                            AND bmattr.seat_attr_value = 'E'             -- only update Eliot cards
	                            JOIN
		                            dbo.idav_reg_system_entities_active adreg WITH (NOEXPAND)
		                            ON adreg.regidno = bmreg.regidno
			                            AND adreg.soridno = 8                            -- ADIS
			                            and adreg.primaryinsor = 'Y' --added 8/26/2020 will be introduced with workday implementation
	                            JOIN
		                            dbo.ida_se_name isn WITH ( NOLOCK )
		                            ON isn.sen_se_id_no = adreg.seidno
			                            AND isn.sen_obsolete = 'N'
			                            AND isn.sen_name_type = 'ADISFMTNAME'
	                            ORDER BY IdentNo
	                            OFFSET {0} ROWS FETCH NEXT {1} ROWS ONLY",
                                rowsFetched, 
                                _dRATaskOptions.InputBatchSize))
                    .AsNoTracking();

                    // yield return each result for processing
                    var count = 0;
                    foreach (var result in query)
                    {
                        count++;
                        yield return result;
                    }
                    rowsFetched += count;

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