using IdentityModel.Client;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using wusmbadgetobmhub.Models;


namespace wusmbadgetobmhub.Data
{
    public class BadgeMasterDbContext : DbContext
    {

        private readonly DbContextOptions<BadgeMasterDbContext> _dbContextOptions;
        private readonly IConfiguration _dbConfiguration;
       
        /// <summary>
        /// return a new context
        /// </summary>
        /// <remarks>
        /// see: https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/
        /// </remarks>
        /// <returns></returns>
        public BadgeMasterDbContext NewContext()
        {
            return new BadgeMasterDbContext(_dbContextOptions, _dbConfiguration);
        }

        public BadgeMasterDbContext(DbContextOptions<BadgeMasterDbContext> options, IConfiguration config)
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


       

        public DbSet<MedicalBadgeImportStagingModel> MedicalBadgeImportStagingModels => (DbSet<MedicalBadgeImportStagingModel>)Set<MedicalBadgeImportStagingModel>();
    }
}
