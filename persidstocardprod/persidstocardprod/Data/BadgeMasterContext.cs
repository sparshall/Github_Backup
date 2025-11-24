using persidstocardprod.Models;
using Microsoft.EntityFrameworkCore;

namespace persidstocardprod.Data
{
    public class BadgeMasterContext : DbContext
    {


        private readonly DbContextOptions<BadgeMasterContext> _dbContextOptions;
        private readonly IConfiguration _dbConfiguration;

        /// <summary>
        /// return a new context
        /// </summary>
        /// <remarks>
        /// see: https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/
        /// </remarks>
        /// <returns></returns>
        public BadgeMasterContext NewContext()
        {
            return new BadgeMasterContext(_dbContextOptions, _dbConfiguration);
        }


        /// <summary>
        /// BadgeMasterDB Context
        /// </summary>
        public BadgeMasterContext(DbContextOptions<BadgeMasterContext> options, IConfiguration config)
            : base(options)
        {
            _dbContextOptions = options;
            _dbConfiguration = config;

            // read value(s) from appsettings using _config 
            _timeout = config.GetValue<int>("BadgeMasterContextOptions:CommandTimeout");
            if (_timeout > 0)
            {
                Database.SetCommandTimeout(_timeout);
            }

        }

        private int _timeout = 500;
        public DbSet<IdaUidName> IdaUidName => Set<IdaUidName>();
        public DbSet<IdaUidSsn> IdaUidSsn => Set<IdaUidSsn>();
        public DbSet<IdtWorkdayWorkerCoreStage> IdtWorkdayWorkerCoreStage => Set<IdtWorkdayWorkerCoreStage>();
        public DbSet<PersonAttributes> PersonAttributes => Set<PersonAttributes>();
        public DbSet<PersonIds> PersonIds => Set<PersonIds>();
        public DbSet<WupeopleidXref> WupeopleidXref => Set<WupeopleidXref>();
        public DbSet<IdaEliotFormattedName> IdaEliotFormattedNames => Set<IdaEliotFormattedName>();
    }

}