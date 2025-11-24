namespace wdstutopncdemog.Options
{
    public sealed class ApplicationOptions
    {
        public AuthOptions AuthOptions { get; set; } = new AuthOptions();

        public DRATaskOptions DRATaskOptions { get; set; } = new DRATaskOptions();

		public DRAFileIOOptions DRAFileIOOptions { get; set; } = new DRAFileIOOptions();

		public StudentFilterOptions FilterOptions { get; set; } = new();

	}
}