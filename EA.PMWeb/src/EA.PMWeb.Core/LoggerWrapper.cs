using System;
using Microsoft.Extensions.Logging;

namespace EA.PMWeb.Core
{
    public interface ILoggerWrapper
    {
        void Information(string message);
        void Fatal(string message, Exception exception);
    }

    public class LoggerWrapper : ILoggerWrapper
    {
        private readonly ILogger<LoggerWrapper> _logger;

        public LoggerWrapper(ILogger<LoggerWrapper> logger)
        {
            _logger = logger;
        }

        public void Information(string message)
        {
            _logger.LogInformation(message);
        }

        public void Fatal(string message, Exception exception)
        {
            _logger.LogCritical(exception, message);
        }
    }
}
