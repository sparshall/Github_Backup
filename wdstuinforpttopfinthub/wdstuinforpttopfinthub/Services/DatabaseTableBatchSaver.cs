using Microsoft.EntityFrameworkCore;

namespace wdstuinforpttopfinthub.Services;

public interface IDatabaseTableBatchSaver<TDbContext> where TDbContext : DbContext
{
    public int SaveDtosIntoEntities<TDto, TEntity>(IEnumerable<TDto> items, Func<TDto, TEntity> itemFunc)
        where TDto : class
        where TEntity : class;
    public int SaveEntities<TEntity>(IEnumerable<TEntity> items)
        where TEntity : class;
}
public record DatabaseTableBatchSaver<TDbContext>(TDbContext DbContext)
    : IDatabaseTableBatchSaver<TDbContext> where TDbContext : DbContext
{
    public int SaveDtosIntoEntities<TDto, TEntity>(IEnumerable<TDto> items, Func<TDto, TEntity> predicate)
        where TDto : class
        where TEntity : class
    {
        int saved = 0;

        var batcher = Batch.For(items);
        while (batcher.TryGetNextBatch(out IEnumerable<TDto> batch))
            saved += saveRange(batch.Select(batchItem => predicate(batchItem)));
        
        return saved;
    }

    public int SaveEntities<TEntity>(IEnumerable<TEntity> items)
        where TEntity : class
    {
        int saved = 0;

        var batcher = Batch.For(items);
        while (batcher.TryGetNextBatch(out IEnumerable<TEntity> batch))
            saved += saveRange(batch);

        return saved;
    }
    private int saveRange<TEntity>(IEnumerable<TEntity> items)
        where TEntity : class
    {
        try
        {
            DbContext.Set<TEntity>().AddRange(items.ToArray());
            return DbContext.SaveChanges();
        }
        catch (Exception ex)
        {
            throw new Exception($"{nameof(saveRange)} failed for type: '{typeof(TEntity).Name}'.", ex);
        }
    }
}


