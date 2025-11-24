using System;
using System.Collections.Generic;

namespace EA.Atrium.Services
{
    /// <summary>
    /// return status from api 
    /// </summary>
    public class AtriumResult
    {

        /// <summary>
        /// status of the request
        /// </summary>
        public enum AtriumStatus
        {
            /// <summary>
            /// error: not initialized
            /// </summary>
            Unknown,
            /// <summary>
            /// the request was successful
            /// </summary>
            Success,
            /// <summary>
            /// the request did not pass validations and was not submitted to atrium
            /// </summary>
            FailedValidations,
            /// <summary>
            /// atrium return a 'PARTIAL' response
            /// </summary>
            Partial,
            /// <summary>
            /// atrium returned an 'ERROR' response
            /// </summary>
            Error
        }

        /// <summary>
        /// status of the request
        /// </summary>
        public AtriumStatus Status { get; set; } = AtriumStatus.Unknown;

        /// <summary>
        /// will be true if status is SUCCESS; false if PARTIAL or ERROR or FAILEDVALIDATIONS
        /// </summary>
        public bool IsSuccess
        {
            get { return Status == AtriumStatus.Success; }
        }

        /// <summary>
        /// messages from validation or atrium
        /// </summary>
        public List<string> Messages { get; set; } = new List<string>();

    }

    /// <summary>
    /// return status from api (when a return type is expected)
    /// </summary>
    public class AtriumResult<TResult> : AtriumResult
    {

        /// <summary>
        /// construct with result
        /// </summary>
        /// <param name="result"></param>
        public AtriumResult(TResult result)
        {
            _result = result;
        }

        private TResult _result;

        /// <summary>
        /// the normalized result from atrium
        /// </summary>
        /// <remarks>
        /// only valid when Partial or Success
        /// </remarks>
        public TResult Result
        {
            get
            {
                return _result;
            }
        }
    }
}
