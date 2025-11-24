using persidstocardprod.Models;

namespace persidstocardprod.Services
{
    public interface IIdtWorkdayWorkerCoreStageService
    {

        /// <summary>
        /// Replicate IDA Name data
        /// </summary>
        /// <returns>
        ///     rows replicated
        /// </returns>
        Task<List<CustomEmailWarningMessageModel>> ReplicateIdtWorkdayWorkerCoreStageAsync();
    }
}
