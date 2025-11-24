using Microsoft.EntityFrameworkCore;
using wdstutowusmfusion.Models;

namespace wdstutowusmfusion.Data
{
    public class AuxDbContext : DbContext
    {
        public AuxDbContext(DbContextOptions<AuxDbContext> options)
            : base(options)
        {

        }

        public DbSet<StudentTimeLastActiveRow> StudentTimeLastActiveRows { get; set; }
    }
}
