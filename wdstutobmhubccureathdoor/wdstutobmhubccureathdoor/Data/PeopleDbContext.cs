using IdentityModel.Client;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using wdstutobmhubccureathdoor.Models;


namespace wdstutobmhubccureathdoor.Data
{
    public class PeopleDbContext : DbContext
    {

        private readonly DbContextOptions<PeopleDbContext> _dbContextOptions;
        private readonly IConfiguration _dbConfiguration;

        /// <summary>
        /// return a new context
        /// </summary>
        /// <remarks>
        /// see: https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/
        /// </remarks>
        /// <returns></returns>
        public PeopleDbContext NewContext()
        {
            return new PeopleDbContext(_dbContextOptions, _dbConfiguration);
        }

        public PeopleDbContext(DbContextOptions<PeopleDbContext> options, IConfiguration config)
            : base(options)
        {
            _dbContextOptions = options;
            _dbConfiguration = config;
            // _config = config;
            var timeout = config.GetValue<int>("PeopleDbContextOptions:CommandTimeout");

            if (timeout > 0)
            {
                Database.SetCommandTimeout(timeout);
            }
        }


      

         public DbSet<AthleticTeamMembershipModel> AthleticTeamMembershipModels => (DbSet<AthleticTeamMembershipModel>)Set<AthleticTeamMembershipModel>();
    }
}
