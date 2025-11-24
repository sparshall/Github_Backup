
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace wdhrtobmhubpers.Services
{
    /// <summary>
    /// bulk copy service
    /// </summary>
    public interface IBulkCopyService<TDestinationDBContext> where TDestinationDBContext : DbContext
    {
        /// <summary>
        /// drop schema
        /// </summary>
        /// <param name="dbSetType">type used to determine schema</param>
        /// <returns></returns>
        Task DropSchemaAsync(Type dbSetType);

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
        Task RecreateAllSchemasAsync(bool includeIdentityPK = false);

        /// <summary>
        /// copy a pagable sql data source into the destination context
        /// </summary>
        /// <param name="dbSetType">destination EF type</param>
        /// <param name="sqlBulkCopyOptions">see Microsoft.Data.SqlClient.SQLBulkCopyOptions</param>
        /// <param name="createReaderFunc">function to create a reader for a page</param>
        /// <returns>number of rows copied</returns>
        Task<int> CopyFromSourceToDestinationAsync(
            Type dbSetType,
            SqlBulkCopyOptions sqlBulkCopyOptions,
            Func<int /*pageSizeInRows*/, int /*pageOffsetInRows*/, SqlDataReader /*readerCreated*/> createReaderFunc);
    }
}
