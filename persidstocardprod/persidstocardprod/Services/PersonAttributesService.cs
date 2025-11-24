using persidstocardprod.Data;
using Microsoft.EntityFrameworkCore;
using persidstocardprod.Models;
using persidstocardprod.Options;
using Microsoft.Extensions.Options;

namespace persidstocardprod.Services
{
    public class PersonAttributesService : IPersonAttributesService
    {
        private readonly BadgeMasterContext _badgeMasterContext;
        private readonly IDARegistryContext _idaRegistryContext;
        private readonly DRATaskOptions _dRATaskOptions;


        public PersonAttributesService(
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
        public async Task<List<CustomEmailWarningMessageModel>> ReplicatePersonAttributesAsync()
        {

            // target 
            var badgeMasterContext = _badgeMasterContext.NewContext();
            await badgeMasterContext.Database.OpenConnectionAsync();
            int count = 0;
            try
            {
                // truncate target table
                await badgeMasterContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.bgt_person_attributes");

                // retrieve each row from source and insert into target
                await foreach (var personAttributes in RetrievePersonAttributesAsync())
                {

                    // add to context and save
                    await badgeMasterContext.AddAsync(new PersonAttributes(personAttributes));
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
        private async IAsyncEnumerable<PersonAttributesWithStudentId> RetrievePersonAttributesAsync()
        {
            var idaRegistryContext = _idaRegistryContext.NewContext();
            await idaRegistryContext.Database.OpenConnectionAsync();
            try
            {
                var continuePaging = true;
                var lastUatUidIdNo = -1;
                while (continuePaging)
                {
                    var query = idaRegistryContext.PersonAttributesWithStudentId
                    .FromSqlRaw<PersonAttributesWithStudentId>(
                        string.Format(
                            @"; WITH unique_uid as (
	                            SELECT DISTINCT TOP {0} x.uat_uid_id_no from dbo.ida_uid_attributes x  WITH (NOLOCK) where x.uat_uid_id_no > {1} AND x.uat_obsolete = 'N' AND x.uat_attr_code IN (11,17,12,22) order by x.uat_uid_id_no
	                            )
                            SELECT
                                    (0) pat_id_no,
                                    (curr_stdt_emp.uat_uid_id_no ) pat_uid, 
	                                GETDATE() pat_create_dt, 
                                    ( CASE WHEN (SELECT MAX(x.uat_id_no) FROM dbo.ida_uid_attributes x WHERE x.uat_uid_id_no = curr_stdt_emp.uat_uid_id_no AND x.uat_attr_code = 11 AND x.uat_obsolete = 'N') IS NOT NULL THEN 'Y' 	ELSE 'N' END ) pat_is_curr_stdt,
                                    ( CASE WHEN (SELECT MAX(x.uat_id_no) FROM dbo.ida_uid_attributes x WHERE x.uat_uid_id_no = curr_stdt_emp.uat_uid_id_no AND x.uat_attr_code = 17 AND x.uat_obsolete = 'N') IS NOT NULL THEN 'Y' 	ELSE 'N' END ) pat_is_curr_empl,
                                    ( SELECT stdt_prime_div.uat_attr_value FROM dbo.ida_uid_attributes stdt_prime_div WHERE stdt_prime_div.uat_uid_id_no = curr_stdt_emp.uat_uid_id_no AND stdt_prime_div.uat_id_no = (SELECT MAX(x.uat_id_no) FROM dbo.ida_uid_attributes  x WHERE x.uat_uid_id_no = stdt_prime_div.uat_uid_id_no AND x.uat_attr_code = 1 AND x.uat_obsolete = 'N')) pat_stdt_prime_div,
                                    ( SELECT stdt_prime_div.uat_attr_value FROM dbo.ida_uid_attributes stdt_prime_div WHERE stdt_prime_div.uat_uid_id_no = curr_stdt_emp.uat_uid_id_no AND stdt_prime_div.uat_id_no = (SELECT MAX(x.uat_id_no) FROM dbo.ida_uid_attributes  x WHERE x.uat_uid_id_no = stdt_prime_div.uat_uid_id_no AND x.uat_attr_code = 2 AND x.uat_obsolete = 'N')) pat_enroll_status,
	                                'N' pat_is_ac_stdt_eligible,
                                    ( SELECT stdt_prime_div.uat_attr_value FROM dbo.ida_uid_attributes stdt_prime_div WHERE stdt_prime_div.uat_uid_id_no = curr_stdt_emp.uat_uid_id_no AND stdt_prime_div.uat_id_no = (SELECT MAX(x.uat_id_no) FROM dbo.ida_uid_attributes  x WHERE x.uat_uid_id_no = stdt_prime_div.uat_uid_id_no AND x.uat_attr_code = 12 AND x.uat_obsolete = 'N')) pat_primary_role,
                                    ( CASE WHEN COALESCE( ( SELECT stdt_prime_div.uat_attr_value FROM dbo.ida_uid_attributes stdt_prime_div WHERE stdt_prime_div.uat_uid_id_no = curr_stdt_emp.uat_uid_id_no AND stdt_prime_div.uat_id_no = (SELECT MAX(x.uat_id_no) FROM dbo.ida_uid_attributes  x WHERE x.uat_uid_id_no = stdt_prime_div.uat_uid_id_no AND x.uat_attr_code = 22 AND x.uat_obsolete = 'N')), 'N') = 'ELIOT' THEN 'Y' ELSE 'N' END) pat_is_eliot,
                             	    ( SELECT aid_username pid_username FROM dbo.ida_alternative_id  WHERE  aid_uid_id_no = curr_stdt_emp.uat_uid_id_no AND aid_id_type = 4 AND aid_id_no = (SELECT MAX( x.aid_id_no ) FROM dbo.ida_alternative_id x where x.aid_uid_id_no = ida_alternative_id.aid_uid_id_no and x.aid_id_type = ida_alternative_id.aid_id_type ) AND aid_obsolete = 'N' ) StudentId
                                FROM unique_uid curr_stdt_emp  WITH (NOLOCK)
                                ORDER BY curr_stdt_emp.uat_uid_id_no",
                                _dRATaskOptions.InputBatchSize,
                                lastUatUidIdNo))
                    .AsNoTracking();

                    // yield return each result for processing
                    var count = 0;
                    foreach (var result in query)
                    {
                        count++;
                        lastUatUidIdNo = result.pat_uid;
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
