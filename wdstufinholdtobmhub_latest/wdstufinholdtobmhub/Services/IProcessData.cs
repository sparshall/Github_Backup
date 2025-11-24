using wdstufinholdtobmhub.Models;

namespace wdstufinholdtobmhub.Services
{
    public interface IProcessData
    {
        /// <summary>
        /// Retrieve and save the extracted data to the IntDB Database
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>Number of records persisted to DB</returns>
        Task<int> ExtractAsync(string CorrelationID);
       

        /// <summary>
        /// Method that writes records to destination database
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>rows written</returns>
        Task<int> WriteDataAsync(string CorrelationID);
    }
}