namespace wdstutowusmfusion.Options
{
    public sealed class DRAFileIOOptions
    {
        public string OutputPath { get; set; } = String.Empty;  
        public string OutputFile { get; set; } = String.Empty;

        public int PageSize { get; set; } = 500;
        public int GracePeriodWindowInDays { get; set; } = 30;
    }
}
