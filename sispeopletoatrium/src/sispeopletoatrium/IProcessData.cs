using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Threading.Tasks;

namespace sispeopletoatrium
{
    public interface IProcessData
    {
        /// <summary>
        /// Retrieve and save the extracted data to the IntDB Database
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>Number of records persisted to DB</returns>
        Task<int> ExtractAsync(string draId, string correlationID, DateTime startupDateTime);

        /// <summary>
        /// Transform Method.
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns> Number of records transformed.</returns>
        Task<int> TransformAsync(string draId, string correlationID, DateTime startupDateTime);

        /// <summary>
        /// Method that loads results to target system
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>Number of records written</returns>
        Task<int> LoadAsync(string draId, string correlationID, DateTime startupDateTime);

        /// <summary>
        /// Method that sends the Error Records List to the Email in settings.
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>Whether or not the email was able to send.</returns>
        Task<bool> SendWarningEmailAsync(string draId, string correlationID, DateTime startupDateTime);

    }
}
