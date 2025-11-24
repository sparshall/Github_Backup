using wdstufinholdtobmhub.Models;

namespace wdstufinholdtobmhub.Services
{
    public interface IFileImportService
    {
        /// <summary>
        /// Method that loads results to target system
        /// </summary>        
        /// <returns>Number of records written</returns>
        Task<List<CustomEmailWarningMessageModel>> TransferDataDestinationDbAsync();
       
    }
}
