namespace wdsectowdexam.Options
{
    public sealed class DRAFileIOOptions
    {
        public string OutputPath { get; set; } = String.Empty;  

        public string OutputFile { get; set; } = String.Empty;
        public string InputPath { get; set; } = String.Empty;

        public string InputFile { get; set; } = String.Empty;

        public int FileIOPageSize { get; set; } = 500;
    }
}