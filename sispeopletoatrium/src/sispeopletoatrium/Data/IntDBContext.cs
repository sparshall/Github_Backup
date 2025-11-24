using System;
using System.ComponentModel;
using System.Linq;
using sispeopletoatrium.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace sispeopletoatrium.Data
{
    public class IntDBContext : DbContext
    {
        public IntDBContext(DbContextOptions<IntDBContext> options)
            : base(options)
        {
            _dbContextOptions = options;
            _dbConfiguration = null;
        }

        public IntDBContext(DbContextOptions<IntDBContext> options, IConfiguration config)
            : base(options)
        {
            _dbContextOptions = options;
            _dbConfiguration = config;

            var timeout = config.GetValue<int>("IntDbContextOptions:CommandTimeout");
            if (timeout > 0)
            {
                Database.SetCommandTimeout(timeout);
            }
        }

        private readonly DbContextOptions<IntDBContext> _dbContextOptions;
        private readonly IConfiguration _dbConfiguration;

        /// <summary>
        /// return a new context
        /// </summary>
        /// <remarks>
        /// see: https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/
        /// </remarks>
        /// <returns></returns>
        public IntDBContext NewContext()
        {
            if (_dbConfiguration != null) return new IntDBContext(_dbContextOptions, _dbConfiguration);
            return new IntDBContext(_dbContextOptions);
        }

        public void AddLastRunDate(string correlationId, string endpointName, DateTime lastRunDateTime)
        {
            var lastRunDate = new EndpointRunDate
            {
                CorrelationId = correlationId,
                EndpointName = endpointName,
                LastRunDateTime = lastRunDateTime
            };

            EndpointRunDates.Add(lastRunDate);
        }

        public EndpointRunDate GetLastRunDateTime(string endpointName)
        {
            var returnValue = EndpointRunDates
                .Where(h => string.Equals(h.EndpointName, endpointName, StringComparison.InvariantCultureIgnoreCase))
                .OrderByDescending(h => h.Id)
                .FirstOrDefault() ??
            // ======= If Null, Empty Run Date for Endpoint =======
                new EndpointRunDate
                {
                    EndpointName = endpointName
                };

            return returnValue;
        }

        /// <summary>
        /// try and get a parameter
        /// </summary>
        /// <param name="key">key</param>
        /// <param name="param">return value</param>
        /// <returns>true if paramter was provided</returns>
        /// <exception cref="ArgumentNullException"></exception>
        public string GetParameter(string key, string defaultValue = "")
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentNullException(nameof(key), "Cannot find parameter without key.");

            var param = Parameters
                            .Where(p => string.Equals(p.Key, key, StringComparison.InvariantCultureIgnoreCase))?
                            .SingleOrDefault();

            if (param != null) return param.Value;
            return defaultValue;
        }

        public string GetParameter(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentNullException(nameof(key), "Cannot find parameter without key.");
            }

            var param = Parameters
                            .Where(p => string.Equals(p.Key, key, StringComparison.InvariantCultureIgnoreCase))?
                            .Select(p => p.Value)?
                            .First();

            if (param == null || string.IsNullOrEmpty(param.ToString()))
            {
                throw new InvalidOperationException("This application cannot be executed without required runtime parameters.");
            }

            return param;
        }


        public T GetParameter<T>(string key, string defaultValue = "")
        {
            var converter = TypeDescriptor.GetConverter(typeof(T));
            var stringValue = GetParameter(key, defaultValue);
            if (converter.IsValid(stringValue))
                return (T)converter.ConvertFrom(stringValue);
            throw new InvalidOperationException($"The parameter value for '{key}' did not convert to it's expected type.");
        }


        public T GetParameter<T>(string key)
        {
            var param = GetParameter(key);

            var converter = TypeDescriptor.GetConverter(typeof(T));
            if (converter.IsValid(param))
            {
                var returnValue = (T)converter.ConvertFrom(param);

                return returnValue;
            }

            return default;
        }

        /// <summary>
        /// endpoint run date
        /// </summary>
        public DbSet<EndpointRunDate> EndpointRunDates { get; set; }

        /// <summary>
        /// runtime parameters
        /// </summary>
        public DbSet<RuntimeParameter> Parameters { get; set; }

        /// <summary>
        /// working set of people
        /// </summary>
        public DbSet<WorkingSet> WorkingSet { get; set; }

        /// <summary>
        /// audit of work performed
        /// </summary>
        public DbSet<WorkingAudit> WorkingAudit { get; set; }


        /// <summary>
        /// truncate the working set
        /// </summary>
        public async Task TruncateWorkingSetAsync()
        {
            await Database.ExecuteSqlCommandAsync("TRUNCATE TABLE [dbo].[WorkingSet]");
        }

    }
}
