using cardprodqueuetosisbmtable.Models;
using Microsoft.EntityFrameworkCore;

namespace cardprodqueuetosisbmtable.Data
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
        public DbSet<BadgeMasterSource> Source => Set<BadgeMasterSource>();


    }

}