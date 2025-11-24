using wdstutowusmfusion.Services;

namespace wdstutowusmfusion.Models
{
    public class IntegrationKeyResult
    {
        public DateTime Date { get; set; }
        public bool Error { get; set; }
        public string Message { get; set; }
        public int RowCount { get; set; }
        public List<IntegrationKey> Results { get; set; }
    }
}
