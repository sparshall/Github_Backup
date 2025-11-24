using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Mulesoft.Wrappers
{
    public class DbContextWrapper<TEntity> : DbContext
        where TEntity : class
    {
        private readonly string _connectionString;


        public DbContextWrapper(DbContext context)
        {
            if (context == null)
            {
                throw new InvalidOperationException($"Cannot create an instance of {nameof(DbContextWrapper<TEntity>)} without a valid context.");
            }

            if (context.Database.IsSqlServer())
            {
                _connectionString = context.Database?.GetDbConnection()?.ConnectionString;
            }
        }

        public DbSet<TEntity> Entities { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.EnableSensitiveDataLogging(false);
                if (!string.IsNullOrEmpty(_connectionString))
                {
                    optionsBuilder.UseSqlServer(_connectionString);
                }
            }

            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            var schema = GetSchemaName(typeof(TEntity));

            modelBuilder.Entity<TEntity>().ToTable(GetTableName(typeof(TEntity)),schema);


            base.OnModelCreating(modelBuilder);
        }

        private static string GetSchemaName(Type t)
        {
            TableAttribute attr = (TableAttribute)Attribute.GetCustomAttribute(t, typeof(TableAttribute));
            if (attr != null)
            {
                return attr.Schema;
            }
            return string.Empty;
        }

        private static string GetTableName(Type t)
        {
            TableAttribute attr = (TableAttribute)Attribute.GetCustomAttribute(t, typeof(TableAttribute));
            if (attr != null)
            {
                return attr.Name;
            }

            // Pluralized form of the entity type name.
            return $"{t.Name}s";
        }

        /// <summary>
        /// In order to permit unit testing and mocking inside of the XXWorker classes,
        /// define this static method as a Func so a Moq delegate can be created.
        /// </summary>
        public static Func<DbContext, DbContextWrapper<TEntity>> GetTransientDbContext = (DbContext dbContext) =>
        {
            return new DbContextWrapper<TEntity>(dbContext);
        };


    }

}
