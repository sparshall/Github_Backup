using Microsoft.EntityFrameworkCore;

namespace PhysOps.Data.BadgeMasterSource
{

    public class BadgeMasterSourceContext : DbContext
    {

        /// <summary>
        /// SIS DB Context
        /// </summary>
        public BadgeMasterSourceContext(DbContextOptions<BadgeMasterSourceContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// dataset of atrium people
        /// </summary>
        public DbSet<BadgeMasterSourceTable> Source { get; set; }


    }

}