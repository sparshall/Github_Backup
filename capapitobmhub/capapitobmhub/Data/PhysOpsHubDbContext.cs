using capapitobmhub.Models;
using Microsoft.EntityFrameworkCore;

namespace capapitobmhub.Data
{
    public class PhysOpsHubDbContext : DbContext
    {
        public PhysOpsHubDbContext(DbContextOptions<PhysOpsHubDbContext> options)
            : base(options)
        {
        }

        public PhysOpsHubDbContext(DbContextOptions<PhysOpsHubDbContext> options, IConfiguration config)
            : base(options)
        {
            var timeout = config.GetValue<int>("IntDbContextOptions:CommandTimeout");

            if (timeout > 0)
                Database.SetCommandTimeout(timeout);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PhysOpsAcademicPeriodRow>(entity =>
            {
                entity.HasKey(ap => ap.ID);
                entity.Property(ap => ap.ID).ValueGeneratedOnAdd();
            });
        }

        public DbSet<PhysOpsAcademicPeriodRow> pdht_academic_period { get; set; }
    }
}
