using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using wusmbadgetobmhub.Data;
using wusmbadgetobmhub.Models;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace wusmbadgetobmhub.Data
{
    public class LenelDbContext : DbContext
    {
        private readonly DbContextOptions<LenelDbContext> _dbContextOptions;
        private readonly IConfiguration _dbConfiguration;

        public LenelDbContext NewContext()
        {
            return new LenelDbContext(_dbContextOptions, _dbConfiguration);
        }


        public LenelDbContext(DbContextOptions<LenelDbContext> options, IConfiguration config)
            : base(options)
        {
            _dbContextOptions = options;
            _dbConfiguration = config;

            var timeout = config?.GetValue<int>("SrcDbContextOptions:CommandTimeout");

            if (timeout > 0)
            {
                Database.SetCommandTimeout(timeout);
            }
        }


        public DbSet<WusmBadgeDataModel> WusmBadgeData => (DbSet<WusmBadgeDataModel>)Set<WusmBadgeDataModel>();
    }
}

