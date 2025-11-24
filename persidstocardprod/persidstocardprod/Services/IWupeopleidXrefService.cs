using persidstocardprod.Models;

namespace persidstocardprod.Services
{
    public interface IWupeopleidXrefService
    {
        /// <summary>
        /// Replicate Person Artribute data
        /// </summary>
        /// <returns>
        ///     rows replicated
        /// </returns>
        Task<List<CustomEmailWarningMessageModel>> ReplicateWupeopleidXrefAsync();
    }
}
