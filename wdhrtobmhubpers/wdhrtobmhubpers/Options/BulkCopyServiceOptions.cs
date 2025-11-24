namespace wdhrtobmhubpers.Options
{
    /// <summary>
    /// runtime options configured in appsettings.config
    /// </summary>
    public sealed class BulkCopyServiceOptions
    {
        public int SourceReaderBatchSize { get; set; } = 1000;
        public int SqlBulkCopyBatchSize { get; set; } = 0; // 0 is all, or same as SourceReaderBatchSize
        public int BulkCopyTimeout { get; set; } = 60; // 5 min default

    }
}