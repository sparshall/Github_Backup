using System;

namespace EA.Mulesoft
{
    public interface ICorrelationIdManager
    {
        string CorrelationId { get; set; }
    }

    public class CorrelationIdManager : ICorrelationIdManager
    {
        private string _correlationId;

        public string CorrelationId
        {
            get
            {
                if (string.IsNullOrEmpty(_correlationId))
                {
                    throw new ArgumentNullException(nameof(CorrelationId), BaseProvider.CORRELATION_ID_NULL);
                }
                return _correlationId;
            }
            set
            {
                _correlationId = value;
            }
        }
    }
}
