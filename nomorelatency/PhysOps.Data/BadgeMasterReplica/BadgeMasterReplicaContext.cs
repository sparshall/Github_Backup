using Microsoft.EntityFrameworkCore;

namespace PhysOps.Data.BadgeMasterReplica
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
        /// dataset of atrium people
        /// </summary>
        public DbSet<BadgeMasterReplicaTable> Replica { get; set; }


    }

}