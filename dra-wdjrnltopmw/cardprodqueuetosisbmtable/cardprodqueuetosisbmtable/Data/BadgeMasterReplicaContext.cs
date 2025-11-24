using cardprodqueuetosisbmtable.Models;
using Microsoft.EntityFrameworkCore;

namespace cardprodqueuetosisbmtable.Data
{

    public class BadgeMasterReplicaContext : DbContext
    {

        /// <summary>
        /// SIS DB Context
        /// </summary>
        public BadgeMasterReplicaContext(DbContextOptions<BadgeMasterReplicaContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// replica badgemaster dataset
        /// </summary>
        public DbSet<BadgeMasterReplica> Replica => Set<BadgeMasterReplica>();


    }

}