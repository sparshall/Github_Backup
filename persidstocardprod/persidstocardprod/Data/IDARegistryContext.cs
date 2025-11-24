using persidstocardprod.Models;
using Microsoft.EntityFrameworkCore;

namespace persidstocardprod.Data
{

    public class IDARegistryContext : DbContext
    {
        private readonly DbContextOptions<IDARegistryContext> _dbContextOptions;
        private readonly IConfiguration _dbConfiguration;

        /// <summary>
        /// return a new context
        /// </summary>
        /// <remarks>
        /// see: https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/
        /// </remarks>
        /// <returns></returns>
        public IDARegistryContext NewContext()
        {
            return new IDARegistryContext(_dbContextOptions, _dbConfiguration);
        }


        /// <summary>
        /// BadgeMasterDB Context
        /// </summary>
        public IDARegistryContext(DbContextOptions<IDARegistryContext> options, IConfiguration config)
            : base(options)
        {
            _dbContextOptions = options;
            _dbConfiguration = config;

            // read value(s) from appsettings using _config 
            _timeout = config.GetValue<int>("IDARegistryContextOptions:CommandTimeout");
            if (_timeout > 0)
            {
                Database.SetCommandTimeout(_timeout);
            }
        }
        private static int _timeout = 500;

        /// <summary>
        /// dbset for IDA_UID_NAME table
        /// </summary>
        public DbSet<IdaUidName> IdaUidName => Set<IdaUidName>();

        // TODO: add the others

        /// <summary>
        /// dbset for IDA_UID_SSN table
        /// </summary>
        public DbSet<IdaUidSsn> IdaUidSsn => Set<IdaUidSsn>();

        /// <summary>
        /// dbset for workers
        /// </summary>
        public DbSet<IdtWorkdayWorkerCoreStage> IdtWorkdayWorkerCoreStage => Set<IdtWorkdayWorkerCoreStage>();

        /// <summary>
        /// dbset for person attributes
        /// </summary>
        public DbSet<PersonAttributesWithStudentId> PersonAttributesWithStudentId => Set<PersonAttributesWithStudentId>();

        /// <summary>
        /// dbset for person ids
        /// </summary>
        public DbSet<PersonIds> PersonIds => Set<PersonIds>();

        /// <summary>
        /// eliot formatted names
        /// </summary>
        public DbSet<IdaEliotFormattedName> EliotFormattedNames => Set<IdaEliotFormattedName>();

 
    }

}