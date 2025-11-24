using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using sispeopletoatrium.Models;

namespace sispeopletoatrium.Data
{

    public class SisDBContext : DbContext
    {

        private const string SqlCommandToLoadPeople = "atrmp_load_people @keyword = N'updatedata'";

        private readonly DbContextOptions<SisDBContext> _dbContextOptions;
        private readonly IConfiguration _dbConfiguration;

        /// <summary>
        /// return a new context
        /// </summary>
        /// <remarks>
        /// see: https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/
        /// </remarks>
        /// <returns></returns>
        public SisDBContext NewContext()
        {
            return new SisDBContext(_dbContextOptions, _dbConfiguration);
        }

        /// <summary>
        /// SIS DB Context
        /// </summary>
        public SisDBContext(DbContextOptions<SisDBContext> options, IConfiguration config)
            : base(options)
        {
            _dbContextOptions = options;
            _dbConfiguration = config;

            // read value(s) from appsettings using _config 
            _timeout = config.GetValue<int>("SisDBContext:CommandTimeout");
            if (_timeout > 0)
            {
                Database.SetCommandTimeout(_timeout);
            }
        }
        private static int _timeout = 500;

        /// <summary>
        /// dataset of atrium people
        /// </summary>
        public DbSet<SISPerson> AtriumPeopleDelta { get; set; }

        /// <summary>
        /// execute stored procedure to generate deltas to process
        /// </summary>
        /// <returns>
        /// SQL Status, 0 = Success
        /// </returns>
        public async Task ExecuteStoredProcedureToGenerateDeltaAsync()
        {
            //EXEC @return_value = [dbo].[atrmp_load_people] @keyword = N'updatedata'
            var command = Database.GetDbConnection().CreateCommand();
            command.CommandText = SqlCommandToLoadPeople;
            command.CommandType = CommandType.Text;
            command.CommandTimeout = _timeout;

//            command.Parameters.AddRange(new SqlParameter[] { new SqlParameter("@keyword", "udpatedata") });
            try
            {
                await Database.OpenConnectionAsync();
                using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);
                await reader.ReadAsync();
                var returnValue = reader.IsDBNull(0) switch { true => -1, false => reader.GetInt32(0) };
                var returnMessage = reader.IsDBNull(1) switch { true => "Success", false => reader.GetString(1) };
                if (returnValue != 0)
                    throw new Exception($"Execution of stored procedure atrmp_load_people failed with ReturnValue={returnValue} and message of '{returnMessage}'");
            }
            finally
            {
                Database.CloseConnection();
            }

        }

    }

}