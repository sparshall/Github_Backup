namespace PhysOps.Services.BadgeMaster
{
    public interface IBadgeMasterReplicationService
    {
        /// <summary>
        /// replicate badgemaster 
        /// </summary>
        /// <param name="CardId">row to replicate</param>
        Task ReplicateBadgeMaster(string cardId);

    }
}
