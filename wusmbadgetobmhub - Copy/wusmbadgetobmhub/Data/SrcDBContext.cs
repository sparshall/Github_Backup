using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using wusmbadgetobmhub.Data;
using wusmbadgetobmhub.Models;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace wusmbadgetobmhub.Data
{
    public class SrcDbContext : DbContext
    {
        private readonly DbContextOptions<SrcDbContext> _dbContextOptions;
        private readonly IConfiguration _dbConfiguration;

        public SrcDbContext NewContext()
        {
            return new SrcDbContext(_dbContextOptions, _dbConfiguration);
        }


        public SrcDbContext(DbContextOptions<SrcDbContext> options, IConfiguration config)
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

        
        public DbSet<Washu_Badge_Data> Washu_Badge_Data => Set<Washu_Badge_Data>();
    }
}

