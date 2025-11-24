namespace wdhrtobmhubpers.Options
{
    public sealed class ApplicationOptions
    {
        public AuthOptions AuthOptions { get; set; } = default!;
        public DRATaskOptions DRATaskOptions { get; set; } = default!;
        public BulkCopyServiceOptions BulkCopyServiceOptions { get; set; } = default!;
        public MulesoftManagerOptions MulesoftManagerOptions { get; set; } = default!;
    }
}