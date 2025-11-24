using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using wdjrnltopmw.Models;

namespace wdjrnltopmw.Data
{
    public class LookupContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .EnableSensitiveDataLogging();
        }
        public DbSet<JournalSpendCategory> JournalSpendCategory { get; set; }
        public DbSet<JournalWID2RecordNumber> JournalWID2RecordNumber { get; set; }

        public LookupContext() { }

        public LookupContext(DbContextOptions<LookupContext> options, IConfiguration config, ILogger<LookupContext> logger) : base(options)
        {
            // read value(s) from appsettings using _config 
            var timeout = config.GetValue<int>("LookupContextOptions:CommandTimeout");
            if (timeout > 0)
            {
                logger.LogInformation($"Setting LookupContextOptions Database.SetCommandTimeout: {timeout}");
                Database.SetCommandTimeout(timeout);
            }
            else
            {
                logger.LogInformation($"Using default LookupContextOptions Database CommandTimeout");
            }
        }
    }
}
