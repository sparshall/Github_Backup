namespace EA.Atrium.Services
{
    /// <summary>
    /// base class for all responses
    /// </summary>
    public abstract class BaseResponse
    {
        /// <summary>
        /// SUCCESS, ERROR or PARTIAL
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// will be false if status is ERROR or PARTIAL
        /// </summary>
        public bool success { get; set; }

        /// <summary>
        /// message describing errors or approvals
        /// </summary>
        public string message { get; set; }

        /// <summary>
        /// Error code. Depending on the status, if it’s a success, this code will have
        ///  the format “APPRXXX”. In case of a failure, will be “DENYXXX” and if it’s a
        /// partial success will be “PARXXX
        /// </summary>
        public string response_code { get; set; }


    }
}
