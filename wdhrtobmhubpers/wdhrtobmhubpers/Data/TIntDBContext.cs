using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using wdhrtobmhubpers.Models;

namespace wdhrtobmhubpers.Data
{
    public class TIntDbContext : DbContext
    {

        /// <summary>
        /// command to execute delta procedure
        /// </summary>
        private const string SqlCommandToExecuteDelta = "EXEC @returnValue = dbo.bgp_delta_workers @correlationId";

        public TIntDbContext(DbContextOptions<TIntDbContext> options)
            : base(options)
        {
        }

        public TIntDbContext(DbContextOptions<TIntDbContext> options, IConfiguration config)
            : base(options)
        {
            var timeout = config.GetValue<int>("TIntDbContextOptions:CommandTimeout");
            if (timeout > 0)
            {
                Database.SetCommandTimeout(timeout);
            }
        }


        /// <summary>
        /// setup composite keys
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StagedWorkerIds>().HasKey(c => new { c.WorkerId, c.EffectiveDate });
            modelBuilder.Entity<StagedWorkerDemographics>().HasKey(c => new { c.WorkerId, c.EffectiveDate });
            modelBuilder.Entity<StagedWorkerProfile>().HasKey(c => new { c.WorkerId, c.EffectiveDate });
            modelBuilder.Entity<StagedWorkerProfilePosition>().HasKey(c => new { c.WorkerId, c.EffectiveDate, c.PositionId });
        }


        /// <summary>
        /// staged workers
        /// </summary>
        public DbSet<StagedWorkers> StagedWorkers => Set<StagedWorkers>();

        /// <summary>
        /// staged worker ids
        /// </summary>
        public DbSet<StagedWorkerIds> StagedWorkerIds => Set<StagedWorkerIds>();

        /// <summary>
        /// staged worker demographics
        /// </summary>
        public DbSet<StagedWorkerDemographics> StagedWorkerDemographics => Set<StagedWorkerDemographics>();

        /// <summary>
        /// staged worker profile
        /// </summary>
        public DbSet<StagedWorkerProfile> StagedWorkerProfile => Set<StagedWorkerProfile>();

        /// <summary>
        /// staged worker profile position
        /// </summary>
        public DbSet<StagedWorkerProfilePosition> StagedWorkerProfilePosition => Set<StagedWorkerProfilePosition>();


        /// <summary>
        /// execute stored procedure to generate deltas
        /// </summary>
        /// <returns>list of warning messages to email</returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<CustomEmailWarningMessageModel>> ExecuteStoredProcedureToGenerateDeltaAsync(string correlationId)
        {
            var messages = new List<CustomEmailWarningMessageModel>();

            var command = Database.GetDbConnection().CreateCommand();
            command.CommandText = SqlCommandToExecuteDelta;
            command.CommandType = CommandType.Text;
            command.CommandTimeout = Database.GetCommandTimeout().GetValueOrDefault(300);
            command.Parameters.Add(new SqlParameter("@correlationId", correlationId));
            var returnValueParam =
                new SqlParameter("@returnValue", System.Data.SqlDbType.Int)
                {
                    Direction = System.Data.ParameterDirection.Output
                };
            command.Parameters.Add(returnValueParam);

            try
            {
                await Database.OpenConnectionAsync();
                using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleResult);
                while (reader.Read())
                    messages.Add(
                        new CustomEmailWarningMessageModel()
                        {
                            ID = reader.GetInt32(0),
                            WorkerId = reader.IsDBNull(1) ? null : reader.GetInt32(1),
                            Level = reader.GetString(2),
                            Message = reader.GetString(3),
                            WhatToDo = reader.GetString(4)
                        });

                // must close reader to get return value (backwards!!!)
                await reader.CloseAsync();
                var returnValue = (returnValueParam.Value as int?).GetValueOrDefault(int.MinValue);
                if (returnValue != 0)
                    throw new Exception($"The delta stored procedure '{SqlCommandToExecuteDelta}', returned a value of {returnValue}");

                return messages;
            }
            finally
            {
                Database.CloseConnection();
            }
        }

    }
}