using wusmbadgetobmhub.Models;

namespace wusmbadgetobmhub.Services
{
    public interface IWashuBadgeDataService
    {

        /// <summary>
        /// Method that loads results to Integration database
        /// </summary>        
        /// <returns>Number of records written</returns>
        Task<int> TransferDataIntoIntDbAsync();

        /// <summary>
        /// Method that loads results to target system
        /// </summary>        
        /// <returns>Number of records written</returns>
        Task<int> TransferDataIntoBadgeMasterDbAsync();


    }
}
