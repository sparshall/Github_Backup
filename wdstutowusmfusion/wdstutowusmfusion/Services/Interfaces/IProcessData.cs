namespace wdstutowusmfusion.Services.Interfaces
{
    public interface IProcessData
    {
        /// <summary>
        /// Retrieve and save the extracted data to the IntDB Database
        /// </summary>
        /// <param name="correlationId"></param>
        /// <returns>Number of records persisted to DB</returns>
        int Extract(string correlationId);

        /// <summary>
        /// Transform Method.
        /// </summary>
        /// <param name="correlationId"></param>
        /// <returns> Number of records transformed.</returns>
        int TransformData(string correlationId);

        /// <summary>
        /// Method that writes records to Filesystem.
        /// </summary>
        /// <param name="correlationId"></param>
        /// <returns>Number of records written</returns>
        int WriteData(string correlationId);

        /// <summary>
        /// Method that sends the Error Records List to the Email in settings.
        /// </summary>
        /// <param name="correlationId"></param>
        /// <returns>Whether or not the email was able to send.</returns>
        bool SendWarningEmail(string correlationId);

    }
}
