using sisstutot2flexdan.Models.T2;

namespace sisstutot2flexdan.Options
{
    public sealed class ApplicationOptions
    {
        public AuthOptions AuthOptions { get; set; }

        public DRATaskOptions DRATaskOptions { get; set; }

        public DRAFileIOOptions DRAFileIOOptions { get; set; }
        public T2FlexDefaultOptions T2FlexDefaultOptions { get; set; }
    }
}
