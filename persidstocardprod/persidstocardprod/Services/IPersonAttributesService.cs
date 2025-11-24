using persidstocardprod.Models;

namespace persidstocardprod.Services
{
    public interface IPersonAttributesService
    {

        /// <summary>
        /// Replicate Person Artribute data
        /// </summary>
        /// <returns>
        ///     rows replicated
        /// </returns>
        Task<List<CustomEmailWarningMessageModel>> ReplicatePersonAttributesAsync();
    }
}
