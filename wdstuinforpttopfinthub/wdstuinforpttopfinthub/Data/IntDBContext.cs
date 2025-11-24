using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using wdstuinforpttopfinthub.Models;
using wdstuinforpttopfinthub.Services;

namespace wdstuinforpttopfinthub.Data
{
    public class IntDbContext : DbContext
    {
        #region construction

        public IntDbContext(DbContextOptions<IntDbContext> options)
            : base(options)
        {
        }

        private IConfiguration _config;
        private readonly IDatabaseTableTruncator<IntDbContext> _truncator;
        private readonly IDatabaseTableBatchSaver<IntDbContext> _batchSaver; 

        public IntDbContext(DbContextOptions<IntDbContext> options, IConfiguration config)
            : base(options)
        {
            _config = config;
            _truncator = new DatabaseTableTruncator<IntDbContext>(this);
            _batchSaver = new DatabaseTableBatchSaver<IntDbContext>(this);
            var timeout = config.GetValue<int>("IntDbContextOptions:CommandTimeout");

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

        #endregion construction

        #region api

        public int TruncateTable<TEntity>() where TEntity : class
            => _truncator.TruncateTable<TEntity>();
        public int SaveRange<TEntity>(IEnumerable<TEntity> items) where TEntity : class
            => _batchSaver.SaveEntities(items);
        public int SaveRangeForDto<TDto, TEntity>(IEnumerable<TDto> items, Func<TDto, TEntity> itemFunc) where TDto : class where TEntity : class
            => _batchSaver.SaveDtosIntoEntities(items, itemFunc);


        #endregion api

        #region DbSets

        public DbSet<EndpointRunDate> EndpointRunDates { get; set; }
        public DbSet<RuntimeParameter> Parameters { get; set; }
        public DbSet<IntDbInputItem> DbInputItems { get; set; }
        public DbSet<SourceError> SourceErrors { get; set; }
        public DbSet<IntDbOutputItem> DbOutputItems { get; set; }

        #endregion DbSets


        #region delivered api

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

        #endregion delivered api
    }
}