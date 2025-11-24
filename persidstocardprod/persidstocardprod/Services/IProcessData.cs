using persidstocardprod.Models;

namespace persidstocardprod.Services
{
    public interface IProcessData
    {
        /// <summary>
        /// Method that writes records to Filesystem.
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>messages returned by services</returns>
        List<CustomEmailWarningMessageModel> WriteData(string CorrelationID);   
        
        /// <summary>
        /// Method that sends the Error Records List to the Email in settings.
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>Whether or not the email was able to send.</returns>
        bool SendWarningEmail(string CorrelationID, List<CustomEmailWarningMessageModel> messages); 
        
    }
}