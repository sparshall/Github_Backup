using System;

namespace EA.Mulesoft
{
    public interface IBaseProvider
    {
        void SetCorrelationId(string correlationId);
    }

    public abstract class BaseProvider
    {
        public const string OPTIONS_INVALID = "Options provided are invalid:";

        public const string CORRELATION_ID_NULL = "EA.Mulesoft: Correlation ID must be set prior to making API calls. Use Provider.SetCorrelationId(correlationId) in DRA1.RunAsync().";

        private readonly ICorrelationIdManager _correlationIdManager;

        protected BaseProvider(ICorrelationIdManager correlationIdManager)
        {
            _correlationIdManager = correlationIdManager;
        }

        public void SetCorrelationId(string correlationId)
        {
            if (string.IsNullOrEmpty(correlationId))
            {
                throw new ArgumentException(CORRELATION_ID_NULL);
            }
            _correlationIdManager.CorrelationId = correlationId;
        }

        protected string CorrelationId
        {
            get
            {
                return _correlationIdManager.CorrelationId;
            }
        }
    }
}
