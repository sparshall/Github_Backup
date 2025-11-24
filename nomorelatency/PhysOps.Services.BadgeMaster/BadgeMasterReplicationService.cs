using Microsoft.EntityFrameworkCore;
using PhysOps.Data.BadgeMasterReplica;
using PhysOps.Data.BadgeMasterSource;

namespace PhysOps.Services.BadgeMaster
{
    public class BadgeMasterReplicationService : IBadgeMasterReplicationService
    {
        private readonly BadgeMasterSourceContext _badgeMasterSourceContext;
        private readonly BadgeMasterReplicaContext _badgeMasterReplicaContext;

        public BadgeMasterReplicationService( 
            BadgeMasterSourceContext badgeMasterSourceContext,
            BadgeMasterReplicaContext badgeMasterReplicaContext
            )
        {
            _badgeMasterSourceContext = badgeMasterSourceContext;
            _badgeMasterReplicaContext = badgeMasterReplicaContext;
        }


        /// <summary>
        /// replicate a badgemaster row
        /// </summary>
        /// <param name="cardId"></param>
        public async Task ReplicateBadgeMaster(string cardId)
        {
            await _badgeMasterReplicaContext.Database.OpenConnectionAsync();
            try
            {
                // query required source badgemaster entry
                var badgeMasterSource =
                    await queryBadgeMasterSourceAsync()
                    ?? throw new Exception($"expected badgemaster entry not found; cardId = {cardId}");

                // query optional badgemaster replica
                var badgeMasterReplica = await queryBadgeMasterReplicaAsync();

                // create if not found, update otherwise
                badgeMasterReplica =
                    badgeMasterReplica switch
                    {
                        null => await createBadgeMasterReplicaAsync(badgeMasterSource),
                        not null => updateBadgeMasterReplica(badgeMasterReplica, badgeMasterSource)
                    };

                // save the changes
                await _badgeMasterReplicaContext.SaveChangesAsync();
            }
            finally
            {
                await _badgeMasterReplicaContext.Database.CloseConnectionAsync();
            }
            return;

            // query the source badgemaster entry
            async Task<BadgeMasterSourceTable?> queryBadgeMasterSourceAsync()
            {
                await _badgeMasterSourceContext.Database.OpenConnectionAsync();
                try
                {
                    var query = _badgeMasterSourceContext
                        .Source
                        .Where(s => s.CardId == cardId)
                        .AsNoTracking();
                    return await query.FirstOrDefaultAsync<BadgeMasterSourceTable>();
                }
                finally
                {
                    await _badgeMasterSourceContext.Database.CloseConnectionAsync();
                }
            }

            // query the replica badgemaster entry
            async Task<BadgeMasterReplicaTable?> queryBadgeMasterReplicaAsync()
            {
                var query = _badgeMasterReplicaContext
                    .Replica
                    .Where(s => s.CardId == cardId);
                return await query.FirstOrDefaultAsync<BadgeMasterReplicaTable>();
            }

            // create new
            async Task<BadgeMasterReplicaTable> createBadgeMasterReplicaAsync(BadgeMasterSourceTable badgeMasterSource) 
            {
                var badgeMasterReplica = new BadgeMasterReplicaTable()
                {
                    IdentNo = badgeMasterSource.IdentNo,
                    CardId = badgeMasterSource.CardId,
                    WuPeopleId = badgeMasterSource.WuPeopleId,
                    CardCreateDate = badgeMasterSource.CardCreateDate,
                    LostCardCode = badgeMasterSource.LostCardCode,
                    FirstName = badgeMasterSource.FirstName,
                    LastName = badgeMasterSource.LastName
                };
                await _badgeMasterReplicaContext.AddAsync(badgeMasterReplica);
                return badgeMasterReplica;
            }

            // upate existing
            BadgeMasterReplicaTable updateBadgeMasterReplica(BadgeMasterReplicaTable badgeMasterReplica, BadgeMasterSourceTable badgeMasterSource)
            {   
                badgeMasterReplica.CardId = badgeMasterSource.CardId;
                badgeMasterReplica.WuPeopleId = badgeMasterSource.WuPeopleId;
                badgeMasterReplica.CardCreateDate = badgeMasterSource.CardCreateDate;
                badgeMasterReplica.LostCardCode = badgeMasterSource.LostCardCode;
                badgeMasterReplica.FirstName = badgeMasterSource.FirstName;
                badgeMasterReplica.LastName = badgeMasterSource.LastName;
                return badgeMasterReplica;
            }
        }
    }
}
