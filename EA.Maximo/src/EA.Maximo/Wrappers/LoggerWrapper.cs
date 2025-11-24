using System;
using Microsoft.Extensions.Logging;

namespace EA.Maximo.Wrappers
{
    public interface ILoggerWrapper<T>
        where T : class
    {
        void Information(string message);

        void Fatal(string message, Exception exception);

        void Warn(string message);
    }

    public class LoggerWrapper<T> : ILoggerWrapper<T>
        where T : class
    {
        private readonly ILogger<T> _logger;

        public LoggerWrapper(ILogger<T> logger)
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

        public void Warn(string message)
        {
            _logger.LogWarning(message);
        }
    }
}
