namespace atrpaydedctowdpay.Options
{
    public sealed class ApplicationOptions
    {
        public AuthOptions AuthOptions { get; set; }

        public DRATaskOptions DRATaskOptions { get; set; }

        public DRAFileIOOptions DRAFileIOOptions { get; set; }
    }
}
