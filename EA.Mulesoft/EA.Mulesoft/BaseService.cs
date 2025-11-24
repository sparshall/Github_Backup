using System;
using System.IO;
using System.Threading.Tasks;
using EA.Mulesoft.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft
{
    /// <summary>
    /// Abstract base class for all API service implementations. This class marshals common
    /// features across service endpoint workers and simplifies the creation of new services.
    /// </summary>
    /// <typeparam name="TService">A class-type implementation representing the service endpoint worker exposing methods for service data.</typeparam>
    public abstract class BaseService<TService>
        where TService : class
    {
        public const string EFCORE_DUPLICATE_KEY = "The instance of entity type '{0}' cannot be tracked because another instance with the same key value for '{1}' is already being tracked.";
        public const string RESULTS_DB_FAIL = "Could not save data to the DB context. Transaction will be rolled back.";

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

        protected async Task InitializeDatabaseSchemaAsync<TEntity>(DbContext dbContext, string schema)
            where TEntity : class
        {
            if (dbContext == null)
            {
                throw new InvalidOperationException($"Cannot execute {nameof(InitializeDatabaseSchemaAsync)} without a valid context.");
            }

            if (!dbContext.Database.IsSqlServer())
            {
                return;
            }

            _logger.Information($"{GetType().Name} performing database schema maintenance for {schema}.");

            using (var contextWrapper = DbContextWrapper<TEntity>.GetTransientDbContext(dbContext))
            {
                await contextWrapper.Database.OpenConnectionAsync();

                var connection = contextWrapper.Database.GetDbConnection();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (var command = connection.CreateCommand())
                        {
                            command.CommandText = GetEmbeddedScript(schema);
                            command.CommandTimeout = 120;
                            command.Transaction = transaction;

                            await command.ExecuteNonQueryAsync();
                        }
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }

                    transaction.Commit();
                }
            }

            _logger.Information($"Database schema {schema} dropped. Recreating from context.");

            using (var contextWrapper = DbContextWrapper<TEntity>.GetTransientDbContext(dbContext))
            {
                // Automated scripting generates SSMS-compatible GO statements. This doesn't work on all platforms.
                var script = contextWrapper.Database.GenerateCreateScript().Replace("GO", ";");
                                await contextWrapper.Database.OpenConnectionAsync();

                var scriptConnection = contextWrapper.Database.GetDbConnection();
                using (var transaction = scriptConnection.BeginTransaction())
                {
                    try
                    {
                        using (var scriptCommand = scriptConnection.CreateCommand())
                        {
                            scriptCommand.CommandText = script;
                            scriptCommand.CommandTimeout = 120;
                            scriptCommand.Transaction = transaction;

                            await scriptCommand.ExecuteNonQueryAsync();
                        }
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }

                    transaction.Commit();
                }
            }
        }

        protected async Task SaveResultsToDatabaseAsync(DbContext dbContext)
        {
            if (dbContext.ChangeTracker != null && !dbContext.ChangeTracker.HasChanges())
            {
                return;
            }

            using (var transaction = await dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    await dbContext.SaveChangesAsync();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    LogWarning(RESULTS_DB_FAIL, ex);
                    transaction.Rollback();

                    throw ex;
                }
            }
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

        private string GetEmbeddedScript(string name)
        {
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            using (var resource = assembly.GetManifestResourceStream($"EA.Mulesoft.Scripts.{name}.sql"))
            {
                using (var reader = new StreamReader(resource))
                {
                    return reader.ReadToEnd();
                }
            }
        }
    }
}
