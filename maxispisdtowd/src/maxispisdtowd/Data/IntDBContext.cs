using EA.Mulesoft.Models.Domain;
using maxispisdtowd.Models;
using System;
using System.ComponentModel;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace maxispisdtowd.Data
{
    public class IntDBContext : DbContext
    {
        public IntDBContext(DbContextOptions<IntDBContext> options)
            : base(options)
        {
        }

        public IntDBContext(DbContextOptions<IntDBContext> options, IConfiguration config)
            : base(options)
        {
            var timeout = config.GetValue<int>("IntDbContextOptions:CommandTimeout");
            if (timeout > 0)
            {
                Database.SetCommandTimeout(timeout);
            }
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

        public DbSet<EndpointRunDate> EndpointRunDates { get; set; }

        public DbSet<RuntimeParameter> Parameters { get; set; }

        public DbSet<MaxispToWdSource> MaxispToWdSource { get; set; }
        public DbSet<Worker> Workers { get; set; }
    }
}
