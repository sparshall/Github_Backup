using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using System.Text;
using wdhrtobmhubpers.Options;

namespace wdhrtobmhubpers.Services
{
    /// <summary>
    /// bulk copy servce
    /// </summary>
    /// <remarks>
    /// this type is templated so that dependency injection works 
    /// when multiple bulkcopyservices are needed for multiple DESTINATION dbContext
    /// </remarks>
    /// <typeparam name="TDestinationDBContext"></typeparam>
    public class BulkCopyService<TDestinationDBContext> : IBulkCopyService<TDestinationDBContext> where TDestinationDBContext : DbContext
    {
        private readonly TDestinationDBContext _dbContext;
        private readonly BulkCopyServiceOptions _bulkCopyServiceOptions;
        private readonly ILogger<BulkCopyService<TDestinationDBContext>> _logger;

        public BulkCopyService(
            TDestinationDBContext dbContext,
            IOptions<BulkCopyServiceOptions> bulkCopyServiceOptions,
            ILogger<BulkCopyService<TDestinationDBContext>> logger)
        {
            _dbContext = dbContext;
            _bulkCopyServiceOptions = bulkCopyServiceOptions.Value;
            _logger = logger;
        }

        /// <summary>
        /// Drops the table schema and its relation for the provided <paramref name="dbSetType"/>.
        /// </summary>
        /// <param name="dbSetType">The <see cref="DbSet{TEntity}"/>type to drop.</param>
        /// <returns></returns>
        public async Task DropSchemaAsync(Type dbSetType)
        {
            var (dbSetTypeSchema, _) = GetTableName(dbSetType);

            if (string.IsNullOrEmpty(dbSetTypeSchema))
                throw new NotSupportedException($"{dbSetType} is missing the {nameof(TableAttribute)} or {nameof(KeyAttribute)}");

            // Drop all mentions of the tables and its schema.
            _ = await _dbContext.Database.ExecuteSqlRawAsync(
                string.Format(BulkCopyServiceCommands.DropSchema, dbSetTypeSchema));
        }

        /// <summary>
        ///     NOTE: If you intend to <see cref="DropSchema(DbContext, Type)"/> for more than one <see cref="DbSet{TEntity}"/> 
        ///     within the same <see cref="DbContext"/>, call <see cref="RecreateAllSchemas(DbContext, bool, bool)"/> method just ONCE
        ///     <para>Recreates the DbSets and its relations specified in the  <see cref="DbContext"/>
        ///         if not excluded from migration.</para>
        ///     <para>The schema recreation is done based on the <see cref="DbSet{TEntity}"/> specified in the <see cref="DbContext"/>.</para>
        ///     <para>
        ///         To avoid schema recreation or generate recreation script for specific tables, 
        ///         use the fluent API "Metadata.SetIsTableExcludedFromMigrations" in the <see cref="DbContext"/> class.
        ///     </para>
        ///     <para>This is useful if(when) there is a change in the schema.</para>
        /// </summary>
        /// <param name="context">The <see cref="DbContext"/> for which this operation is to be performed on.</param>
        /// <param name="includeIdentityPK">Determines if the primary keys (PKs) of the table should be identity columns. 
        ///     Defaults to <see langword="false"/>.
        /// </param>
        /// <returns>The number of rows affected.</returns>
        public async Task RecreateAllSchemasAsync(bool includeIdentityPK = false)
        {
//            StringBuilder createScript = new StringBuilder(_dbContext.Database.GenerateCreateScript());
            // The 'GO' keyword to group SQL statements, in the way EFCore does is not acceptable by the SQL server.
            // Also, we wouldn't want the 'ID' fields to be identity column as we would want the destination records to mirror the source.
            // This means that the destination database shouldn't generate PK ids.
            //createScript = createScript.Replace("\nGO", "");
            //createScript = includeIdentityPK ? createScript : createScript.Replace("IDENTITY,", ",");

            await _dbContext.Database.EnsureCreatedAsync();

//            _ = await _dbContext.Database.ExecuteSqlRawAsync(createScript.ToString());
        }

        /// <summary>
        /// copy from source to destination
        /// </summary>
        /// <param name="dbSetType"></param>
        /// <param name="options"></param>
        /// <param name="createReaderFunc"></param>
        /// <param name="pageSize"></param>
        /// <returns>number of rows copied</returns>
        public async Task<int> CopyFromSourceToDestinationAsync(
            Type dbSetType,
            SqlBulkCopyOptions sqlBulkCopyOptions,
            Func<int /*pageSizeInRows*/, int /*pageOffsetInRows*/, SqlDataReader /*readerCreated*/> createReaderFunc)
        {
            var (schema, name) = GetTableName(dbSetType);
            var tableFQN = $"{schema}.{name}";

            // create bulk copy
            using var sqlBulkCopy =
                new SqlBulkCopy(
                    _dbContext.Database.GetConnectionString(),
                    sqlBulkCopyOptions)
                {
                    DestinationTableName = tableFQN,
                    BatchSize = _bulkCopyServiceOptions.SqlBulkCopyBatchSize,
                    BulkCopyTimeout = _bulkCopyServiceOptions.BulkCopyTimeout
                };

            var rowsCopied = 0;
            while (true)
            {   
                // create reader for this batch
                using var reader =
                    createReaderFunc(
                        _bulkCopyServiceOptions.SourceReaderBatchSize,
                        rowsCopied);

                // break loop if empty reader
                if (reader == null || !reader.HasRows) break;

                // bulk copy this batch
                await sqlBulkCopy.WriteToServerAsync(reader);
                rowsCopied += sqlBulkCopy.RowsCopied;
            }

            // return aggregate of rows copied
            return rowsCopied;

        }

        /// <summary>
        ///  <para>
        ///  This method assumes that the <see cref="Type"/> in <see cref="BulkCopyOptions.DBSetType"/>:
        ///  i. will be decorated with the <see cref="TableAttribute"/> annotation.
        ///  ii. will have just ONE property decorated with the <see cref="KeyAttribute"/> annotation.
        /// </para>. 
        /// </summary>
        /// <param name="taskID">The correlationID to use in logging.</param>
        /// <param name="options">The <see cref="BulkCopyOptions"/> model object to use in retrieving records
        /// from source to destination.
        /// </param>
        //public void CopyFromSourceToDestination(string taskID, BulkCopyOptions options)
        //{
        //    var optionsHasNullValue = options.GetType().GetProperties()
        //                            .Select(pi => pi.GetValue(options)!)
        //                            .Any(value => value == null);

        //    if (!optionsHasNullValue)
        //    {
        //        var typeNames = new HashSet<Type>();
        //        GetObjectPropertiesWithCustomType(options.DBSetType, ref typeNames, true);

        //        foreach (var type in typeNames)
        //        {
        //            var (schema, name) = GetTableName(type);
        //            var tableFQN = $"{schema}.{name}";
        //            var props = type.GetProperties().Where(prop => Attribute.IsDefined(prop, typeof(KeyAttribute))).FirstOrDefault();

        //            if (!string.IsNullOrWhiteSpace(tableFQN) && props != null)
        //            {
        //                var _skip = options.SkipCount;
        //                bool hasRows = false;

        //                _logger.LogInformation($"{taskID}. Retrieving record for {tableFQN}");

        //                do
        //                {
        //                    using (var reader = ReadDataFromSource(options.SourceDbContext, tableFQN, props.Name, _skip, options.PageSize))
        //                    {
        //                        BulkInsertToDestination(options.DestinationDbContext, reader, tableFQN, SqlBulkCopyOptions.Default);

        //                        _skip += options.PageSize;
        //                        hasRows = reader.HasRows;
        //                    }
        //                } while (hasRows);

        //                _logger.LogInformation($"{taskID}. Record for {tableFQN} successfully inserted.");
        //            }
        //            else
        //                throw new NotSupportedException($"{type.Name} is missing the {nameof(TableAttribute)} or {nameof(KeyAttribute)}");

        //        }
        //    }
        //    else
        //    {
        //        throw new ArgumentNullException(nameof(BulkCopyOptions), "Missing values!");
        //    }
        //}

        //        #region Methods for Database Communication.

        //private SqlDataReader ReadDataFromSource(DbContext context, string tableFQN, string orderColumn, int _skip, int _take)
        //{
        //    var connection = new SqlConnection(context.Database.GetConnectionString());

        //    using (SqlCommand command = new SqlCommand())
        //    {
        //        connection.Open();

        //        command.Connection = connection;
        //        command.CommandText = $"SELECT * FROM {tableFQN} ORDER BY {orderColumn} OFFSET {_skip} ROWS FETCH NEXT {_take} ROWS ONLY";
        //        command.CommandType = CommandType.Text;
        //        var reader = command.ExecuteReader(CommandBehavior.CloseConnection);

        //        return reader;
        //    }
        //}
        //private void BulkInsertToDestination(DbContext context, SqlDataReader record, string tableNameWithSchema, SqlBulkCopyOptions options)
        //{
        //    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(context.Database.GetConnectionString(), options))
        //    {
        //        bulkCopy.DestinationTableName = tableNameWithSchema;
        //        bulkCopy.WriteToServer(record);
        //    }
        //}

        //#endregion

        //#region Methods for working with Types.
        ///// <summary>
        ///// Recursively returns the list of custom <see cref="Type"/>s in the parent class, including the parent, if specified.
        ///// </summary>
        ///// <param name="isParent"> Determines if this <paramref name="type"/> is the parent or not.</param>
        ///// <param name="type"> The parent type to use.</param>
        ///// <param name="typeNames">The collection of <see cref="Type"/>s from the parent object.
        ///// <remarks>
        ///// The <lang="ref"/> parameter is important because of the recursive call.
        ///// The ref parameter must be a <see cref="HashSet{T}"/> to prevent duplication.
        ///// </remarks>
        ///// </param>
        //private void GetObjectPropertiesWithCustomType(Type type, ref HashSet<Type> typeNames, bool isParent = false)
        //{
        //    if (isParent)
        //        typeNames.Add(type);

        //    var properties = type.GetProperties();
        //    foreach (PropertyInfo property in properties)
        //    {
        //        var propertyType = property.PropertyType;

        //        if (propertyType.IsGenericType)
        //        {
        //            propertyType = propertyType.GetGenericArguments()[0];
        //        }
        //        if (propertyType.IsClass && propertyType != typeof(string) && propertyType.Module == type.Module)
        //        {
        //            typeNames.Add(propertyType!);

        //            GetObjectPropertiesWithCustomType(Activator.CreateInstance(propertyType)!.GetType(), ref typeNames);
        //        }
        //    }
        //}

        /// <summary>
        /// Returns the FQN (Fully Qualified Name) for the specified type.
        /// decorated with the <see cref="TableAttribute"/>. 
        /// <para> 
        ///     NOTE: This method assumes that the <see cref="Type"/> is decorated with a <see cref="TableAttribute"/>.
        /// </para>
        /// </summary>
        /// <param name="type">The class type to use in retrieving the FQN.</param>
        /// <returns>a string with the FQN or <see langword="null"/>.</returns>
        static private (string schema, string name) GetTableName(Type type)
        {
            var tableAttribute = type.GetCustomAttribute<TableAttribute>();
            if (tableAttribute == null) return (default!, default!);
            return (tableAttribute.Schema, tableAttribute.Name)!;
        }

        //        #endregion

        ///// <summary>
        ///// bulk copy options
        ///// </summary>
        //public class BulkCopyOptions
        //{
        //    public Type DBSetType { get; set; } = default!;
        //    public DbContext SourceDbContext { get; init; } = default!;
        //    public DbContext DestinationDbContext { get; init; } = default!;
        //    public int SkipCount { get; init; } = 0;
        //    public int PageSize { get; init; }
        //}

    }


}