using persidstocardprod.Models;

namespace persidstocardprod.Services
{
    public interface IIdaEliotFormattedNameService
    {

        /// <summary>
        /// Replicate IDA Eliot Formatted Name data
        /// </summary>
        /// <returns>
        ///     rows replicated
        /// </returns>
        Task<List<CustomEmailWarningMessageModel>> ReplicateIdaEliotFormattedNameAsync();

    }
}
