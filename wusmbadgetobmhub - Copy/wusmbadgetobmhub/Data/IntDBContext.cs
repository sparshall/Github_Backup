using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using wusmbadgetobmhub.Models;

namespace wusmbadgetobmhub.Data
{
    public class IntDbContext : DbContext
    {
        private readonly DbContextOptions<IntDbContext> _dbContextOptions;
        private readonly IConfiguration _dbConfiguration;

        /// <summary>
        /// return a new context
        /// </summary>
        /// <remarks>
        /// see: https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/
        /// </remarks>
        /// <returns></returns>
        public IntDbContext NewContext()
        {
            return new IntDbContext(_dbContextOptions, _dbConfiguration);
        }
        
        public IntDbContext(DbContextOptions<IntDbContext> options, IConfiguration config)
            : base(options)
        {
            _dbContextOptions = options;
            _dbConfiguration = config;

            var timeout = config?.GetValue<int>("IntDbContextOptions:CommandTimeout");

            if (timeout > 0)
            {
                Database.SetCommandTimeout(timeout);
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //            if (!optionsBuilder.IsConfigured)
            //            {
            //                var connectionString = _config.GetConnectionString("IntegrationConnectionString");
            //                optionsBuilder.UseSqlServer(connectionString);
            //#if (DEBUG)
            //                optionsBuilder.LogTo(Console.WriteLine);
            //#endif     
            //            }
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
                .Where(h => string.Equals(h.EndpointName, endpointName))
                .OrderByDescending(h => h.Id)
                .FirstOrDefault() ??
            // ======= If Null, Empty Run Date for Endpoint =======
                new EndpointRunDate
                {
                    EndpointName = endpointName
                };

            return returnValue;
        }

        public string GetParameter(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentNullException(nameof(key), "Cannot find parameter without key.");
            }

            var param = Parameters
                            .Where(p => string.Equals(p.Key, key))?
                            .Select(p => p.Value)?
                            .First();

            if (param == null || string.IsNullOrEmpty(param.ToString()))
            {
                throw new InvalidOperationException("This application cannot be executed without required runtime parameters.");
            }

            return param;
        }

        public T? GetParameter<T>(string key)
        {
            var param = GetParameter(key);

            var converter = TypeDescriptor.GetConverter(typeof(T?));
            if (converter.IsValid(param))
            {
                var returnValue = (T?)converter.ConvertFrom(param);

                return returnValue;
            }
            return default;
        }
        //  public DbSet<EndpointRunDate> EndpointRunDates { get; set; }

        //  public DbSet<RuntimeParameter> Parameters { get; set; }

        public DbSet<EndpointRunDate> EndpointRunDates => Set<EndpointRunDate>();

        public DbSet<RuntimeParameter> Parameters => Set<RuntimeParameter>();

        public DbSet<IntDBModel> IntDBModels => (DbSet<IntDBModel>)Set<IntDBModel>();

        
    }
}
