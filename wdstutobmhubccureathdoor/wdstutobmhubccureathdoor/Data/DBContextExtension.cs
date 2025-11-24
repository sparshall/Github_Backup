using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace wdstutobmhubccureathdoor.Data
{

    public static class DBContextExtension
    {
        public static int Truncate<T>(this DbContext context) where T : class
        {
            var tableNameWithSchema = GetTableName<T>(context);
            string cmd = $"TRUNCATE TABLE {tableNameWithSchema}";
            return context.Database.ExecuteSqlRaw(cmd);
        }

        public static void BulkInsert(this DbContext context, DataTable record, string tableNameWithSchema, SqlBulkCopyOptions options, SqlTransaction transaction)
        {
            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(context.Database.GetDbConnection() as SqlConnection, options, transaction))
            {
                bulkCopy.BatchSize = 10000;
                bulkCopy.DestinationTableName = tableNameWithSchema;
                bulkCopy.WriteToServer(record);
            }
        }

        private static string GetTableName<T>(this DbContext context) where T : class
        {
            var entityType = context.Model.FindEntityType(typeof(T));
            if (entityType != null)
            {
                var schema = entityType?.GetSchema();
                var tableName = entityType?.GetTableName();

                return $"{schema}.{tableName}";
            }
            throw new ArgumentException("Invalid DBSet Type");
        }
    }
}
