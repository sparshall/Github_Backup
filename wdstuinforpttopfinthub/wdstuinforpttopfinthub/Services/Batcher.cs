namespace wdstuinforpttopfinthub.Services;

public static class Batch
{
    public static Batcher<T> For<T>(IEnumerable<T> items, int batchSize = 500)
        => new Batcher<T>(items, batchSize);
}

public record Batcher<T>(IEnumerable<T> Items, int BatchSize = 500)
{
    public int LastPage { get; private set; } 

    public bool TryGetNextBatch(out IEnumerable<T> batch)
    {
        try
        {
            int skip = BatchSize * LastPage++;
            batch = Items.Skip(skip).Take(BatchSize).ToList();
            return batch.Any();
        }
        catch(Exception ex)
        {
            throw new Exception($"{typeof(T).Name}", ex);
        }
    }

}
