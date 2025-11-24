namespace wdhrtobmhubpers.Options
{
    /// <summary>
    /// runtime options configured in appsettings.config
    /// </summary>
    public sealed class MulesoftManagerOptions
    {
        public int WorkerRequestBatchSize { get; set; } = 1000;

    }
}