using wusmbadgetobmhub.Models;

namespace wusmbadgetobmhub.Services
{
    public interface IProcessData
    {
        /// <summary>
        /// Retrieve and save the extracted data to the IntDB Database
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>Number of records persisted to DB</returns>
        int Extract(string CorrelationID); 
        
        /// <summary>
        /// Transform Method.
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns> Number of records transformed.</returns>
        int TransformData(string CorrelationID);

        /// <summary>
        /// Method that writes records to Filesystem.
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>Number of records written</returns>
        int WriteData(string CorrelationID);

        /// <summary>
                /// Method that sends the Error Records List to the Email in settings.
                /// </summary>
                /// <param name="CorrelationID"></param>
                /// <returns>Whether or not the email was able to send.</returns>
        bool SendWarningEmail(string CorrelationID);
        /// <summary>
                /// Method that sends the Error Records List to the Email in settings.
                /// </summary>
                /// <param name="CorrelationID"></param>
                /// <returns>Whether or not the email was able to send.</returns>
        bool SendWarningEmail(string CorrelationID, List<CustomEmailWarningMessageModel> messages);
        /// <summary>
        /// Method that writes records to destination database
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>messages returned by service</returns>
        Task<List<CustomEmailWarningMessageModel>> WriteDataAsync(string CorrelationID);
        /// <summary>
        /// Method that writes records to integration database
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>messages returned by service</returns>
        Task<List<CustomEmailWarningMessageModel>> loadDataAsync(string CorrelationID);
    }
}