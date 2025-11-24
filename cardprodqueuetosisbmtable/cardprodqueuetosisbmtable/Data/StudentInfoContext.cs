using cardprodqueuetosisbmtable.Models;
using Microsoft.EntityFrameworkCore;

namespace cardprodqueuetosisbmtable.Data
{

    public class StudentInfoContext : DbContext
    {

        /// <summary>
        /// SIS DB Context
        /// </summary>
        public StudentInfoContext(DbContextOptions<StudentInfoContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// replica badgemaster model
        /// </summary>
        public DbSet<BadgeMasterReplica> Replica => Set<BadgeMasterReplica>();


    }

}