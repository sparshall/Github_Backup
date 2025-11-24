using persidstocardprod.Models;

namespace persidstocardprod.Services
{
    public interface IPersonIdsService
    {

        /// <summary>
        /// Replicate Person IDS data
        /// </summary>
        /// <returns>
        ///     rows replicated
        /// </returns>
        Task<List<CustomEmailWarningMessageModel>> ReplicatePersonIdsAsync();

    }
}
