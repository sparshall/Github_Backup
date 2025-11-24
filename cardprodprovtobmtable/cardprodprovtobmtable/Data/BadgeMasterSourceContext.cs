using System.Data;
using Microsoft.EntityFrameworkCore;

namespace cardprodprovtobmtable.Data
{

    public class BadgeMasterSourceContext : DbContext
    {
        private const string SqlCommandbmcreate = "dbo.bgp_idap_prov_trans_bm_create";
        private const string SqlCommandbmapply = "dbo.bgp_idap_prov_trans_bm_apply";
        private const string SqlCommandbmbackfill = "dbo.bgp_backfill_badgemasterid_to_people";
        private const string SqlCommandbmupdatecardstatus = "dbo.bgp_update_card_status";
 
        /// <summary>
        /// BadgeMaster Source Context
        /// </summary>
        public BadgeMasterSourceContext(DbContextOptions options, IConfiguration config)
            : base(options)
        {
            _timeout = config.GetValue<int>("BadgeMasterDBContext:CommandTimeout");
            if (_timeout > 0)
            {
                Database.SetCommandTimeout(_timeout);
            }
        }
        
        private static int _timeout = 500;

        /// <summary>
        /// execute stored procedure for provisioning bm create
        /// </summary>
        /// <returns>
        /// SQL Status, 0 = Success
        /// </returns>
        public async Task ExecuteStoredProcedurebmcreateAsync()
        {
            await ExecuteStoredProcedure(SqlCommandbmcreate); 

        }
        /// <summary>
        /// execute stored procedure for provisioning bm apply
        /// </summary>
        /// <returns>
        /// SQL Status, 0 = Success
        /// </returns>
        public async Task ExecuteStoredProcedurebmapplyAsync()
        {
            await ExecuteStoredProcedure(SqlCommandbmapply);
       

        }
        /// <summary>
        /// execute stored procedure for provisioning bm backfill
        /// </summary>
        /// <returns>
        /// SQL Status, 0 = Success
        /// </returns>
        public async Task ExecuteStoredProcedurebmbackfillAsync()
        {
            await ExecuteStoredProcedure(SqlCommandbmbackfill);

        }
        /// <summary>
        /// execute stored procedure for provisioning update card status
        /// </summary>
        /// <returns>
        /// SQL Status, 0 = Success
        /// </returns>
        public async Task ExecuteStoredProcedurebmupatecardstatusAsync()
        {
            await ExecuteStoredProcedure(SqlCommandbmupdatecardstatus);           
        }

        /// <summary>
        /// execute stored procedure for provisioning 
        /// </summary>
        /// <returns>
        ///     true for succes
        /// </returns>
        private async Task ExecuteStoredProcedure(string SqlCommandStoredProcName)
        {
            var command = Database.GetDbConnection().CreateCommand();
            command.CommandText = SqlCommandStoredProcName;
            command.CommandType = CommandType.Text;
            command.CommandTimeout = _timeout;
            
            try
            {
                await Database.OpenConnectionAsync();
                using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleResult);
                await reader.ReadAsync();              
                var returnValue = reader.IsDBNull(0) switch { true => -1, false => reader.GetInt32(0) };
                if (returnValue != 0)
                    throw new Exception($"Execution of stored procedure {SqlCommandStoredProcName} failed with ReturnValue={returnValue}");
            }
            finally
            {
                Database.CloseConnection();
            }

        }

    }

}