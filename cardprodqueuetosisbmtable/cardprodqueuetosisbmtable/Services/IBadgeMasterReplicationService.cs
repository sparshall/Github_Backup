namespace cardprodqueuetosisbmtable.Services
{
    public interface IBadgeMasterReplicationService
    {
        /// <summary>
        /// replicate badgemaster 
        /// </summary>
        /// <param name="CardId">row to replicate</param>
        Task ReplicateBadgeMasterAsync(string cardId);

    }
}
