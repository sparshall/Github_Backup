using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace wdstuinforpttopfinthub.Services;

public interface IDatabaseTableTruncator<TDbContext> where TDbContext : DbContext
{
    public int TruncateTable<TEntity>();
}
public record DatabaseTableTruncator<TDbContext>(TDbContext DbContext) 
    : IDatabaseTableTruncator<TDbContext> where TDbContext : DbContext
{
    public int TruncateTable<TEntity>()
    {
        string? sql = null;
        try
        {
            IEntityType? type = DbContext.Model.FindEntityType(typeof(TEntity));
            if (type is null)
                throw new NullReferenceException($"A DbSet of type '{typeof(TEntity).Name}' was not found in the database context.");
            sql = $"TRUNCATE TABLE {type.GetSchema()}.[{type.GetTableName()}]";
            return DbContext.Database.ExecuteSqlRaw(sql);
        }
        catch (Exception ex)
        {
            throw new Exception($"SQL statement: '{sql}' failed for type: '{typeof(TEntity).Name}'.", ex);
        }
    }


}
