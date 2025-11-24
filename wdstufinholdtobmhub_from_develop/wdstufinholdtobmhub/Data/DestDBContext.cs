using IdentityModel.Client;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using wdstufinholdtobmhub.Models;


namespace wdstufinholdtobmhub.Data
{
    public class DestDbContext : DbContext
    {

        private readonly DbContextOptions<DestDbContext> _dbContextOptions;
        private readonly IConfiguration _dbConfiguration;
       
        /// <summary>
        /// return a new context
        /// </summary>
        /// <remarks>
        /// see: https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/
        /// </remarks>
        /// <returns></returns>
        public DestDbContext NewContext()
        {
            return new DestDbContext(_dbContextOptions, _dbConfiguration);
        }

        public DestDbContext(DbContextOptions<DestDbContext> options, IConfiguration config)
            : base(options)
        {
            _dbContextOptions = options;
            _dbConfiguration = config; 
            // _config = config;
            var timeout = config.GetValue<int>("DestDbContextOptions:CommandTimeout"); 

            if (timeout > 0)
            {
                Database.SetCommandTimeout(timeout);
            }
        }


       

        public DbSet<DestDBModel> DestDBModels => (DbSet<DestDBModel>)Set<DestDBModel>();
    }
}
