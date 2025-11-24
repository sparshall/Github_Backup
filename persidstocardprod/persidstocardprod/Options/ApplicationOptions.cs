namespace persidstocardprod.Options
{
    public sealed class ApplicationOptions
    {
        public AuthOptions AuthOptions { get; set; } = new AuthOptions();

        public DRATaskOptions DRATaskOptions { get; set; } = new DRATaskOptions();

    }
}