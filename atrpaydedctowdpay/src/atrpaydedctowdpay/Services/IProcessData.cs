using System;
using System.Collections.Generic;

namespace atrpaydedctowdpay.Services
{
    public interface IProcessData
    {
        /// <summary>
        /// Retrieve and save the extracted data to the IntDB Database
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>Number of records persisted to DB</returns>
        int Extract(string draId, string correlationID, DateTime startupDateTime);

        /// <summary>
        /// Transform Method.
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns> Number of records transformed.</returns>
        int TransformData(string draId, string correlationID, DateTime startupDateTime);

        /// <summary>
        /// Method that writes records to Filesystem.
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>Number of records written</returns>
        int WriteData(string draId, string correlationID, DateTime startupDateTime);

        /// <summary>
        /// Method that sends the Error Records List to the Email in settings.
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>Whether or not the email was able to send.</returns>
        bool SendWarningEmail(string draId, string correlationID, DateTime startupDateTime);

    }
}
