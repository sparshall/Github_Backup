using persidstocardprod.Models;
using Microsoft.EntityFrameworkCore;

namespace persidstocardprod.Data
{
    public class WuPeopleContext : DbContext
    {
        private readonly DbContextOptions<WuPeopleContext> _dbContextOptions;
        private readonly IConfiguration _dbConfiguration;


        /// <summary>
        /// return a new context
        /// </summary>
        /// <remarks>
        /// see: https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/
        /// </remarks>
        /// <returns></returns>
        public WuPeopleContext NewContext()
        {
            return new WuPeopleContext(_dbContextOptions, _dbConfiguration);
        }



        /// <summary>
        /// StudentInfo Context
        /// </summary>
        public WuPeopleContext(DbContextOptions<WuPeopleContext> options, IConfiguration config)
            : base(options)
        {
            _dbContextOptions = options;
            _dbConfiguration = config;

            // read value(s) from appsettings using _config 
            _timeout = config.GetValue<int>("StudentInfoContextOptions:CommandTimeout");
            if (_timeout > 0)
            {
                Database.SetCommandTimeout(_timeout);
            }
        }
        private static int _timeout = 500;

        /// <summary>
        /// dbset for 
        /// </summary>
        public DbSet<WupeopleidXref> WupeopleidXref => Set<WupeopleidXref>();

    }

}