using EA.Mulesoft.Models.Domain.Organizations;
using Microsoft.EntityFrameworkCore;

namespace wdcchtoarch.Data
{
    public class IntDBContext : DbContext
    {
        public IntDBContext(DbContextOptions<IntDBContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

        }
        public DbSet<CostCenterHierarchy> CostCenterHierarchy { get; set; }
    }
}
