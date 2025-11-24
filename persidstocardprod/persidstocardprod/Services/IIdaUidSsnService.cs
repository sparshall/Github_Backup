using persidstocardprod.Models;

namespace persidstocardprod.Services
{
    public interface IIdaUidSsnService
    {
        /// <summary>
        /// Replicate IDA Ssn data
        /// </summary>
        /// <returns>
        ///     rows replicated
        /// </returns>
        Task<List<CustomEmailWarningMessageModel>> ReplicateIdaUidSsnAsync();
    }
}
