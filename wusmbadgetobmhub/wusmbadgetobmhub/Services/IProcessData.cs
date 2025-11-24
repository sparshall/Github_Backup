using wusmbadgetobmhub.Models;

namespace wusmbadgetobmhub.Services
{
    public interface IProcessData
    {

        /// <summary>
        /// Method that writes records to integration database
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>messages returned by service</returns>
        Task<int> ExtractDataAsync(string CorrelationID);


        /// <summary>
        /// Method that writes records to destination database
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>messages returned by service</returns>
        Task<int> WriteDataAsync(string CorrelationID);

    }
}