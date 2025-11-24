using System;
using EA.Maximo.Wrappers;

namespace EA.Maximo
{
    /// <summary>
    /// Abstract base class for all API service implementations. This class marshals common
    /// features across service endpoint workers and simplifies the creation of new services.
    /// </summary>
    /// <typeparam name="TService">A class-type implementation representing the service endpoint worker exposing methods for service data.</typeparam>
    public abstract class BaseService<TService>
        where TService : class
    {
        private readonly ILoggerWrapper<TService> _logger;

        /// <summary>
        /// Protected constructor. Initializes the common logging and mapping features using the supplied instances.
        /// </summary>
        /// <param name="logger">An <see cref="ILoggerWrapper{T}"/> implementation through which logging will be performed.</param>
        /// <remarks>
        /// Classes inheriting this base class follow a specific pattern and should be located in the "/Services" folder underneath the project.
        /// </remarks>
        protected BaseService(ILoggerWrapper<TService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Writes a critical exception message to the log.
        /// </summary>
        /// <param name="message">A <see cref="string"/> value containing the exception message.</param>
        /// <param name="ex">An <see cref="Exception"/> instance to be logged.</param>
        protected void LogFatal(string message, Exception ex)
        {
            _logger.Fatal(message, ex);
        }

        /// <summary>
        /// Writes an informational message to the log.
        /// </summary>
        /// <param name="message">A <see cref="string"/> value containing the informational message.</param>
        /// <param name="ex">An optional <see cref="Exception"/> instance to be logged.</param>
        protected void LogInformation(string message, Exception ex = null)
        {
            _logger.Information($"{message} {ex?.Message}".Trim());
        }

        /// <summary>
        /// Writes a warning message to the log.
        /// </summary>
        /// <param name="message">A <see cref="string"/> value containing the warning message.</param>
        /// <param name="ex">An optional <see cref="Exception"/> instance to be logged.</param>
        protected void LogWarning(string message, Exception ex = null)
        {
            _logger.Warn($"{message} {ex?.Message}".Trim());
        }
    }
}
