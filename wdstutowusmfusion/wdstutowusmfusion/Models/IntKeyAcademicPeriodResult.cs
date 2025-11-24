namespace wdstutowusmfusion.Models
{
    public class IntKeyAcademicPeriodResult
    {
        public DateTime Date { get; set; }
        public bool Error { get; set; }
        public string Message { get; set; }
        public int RowCount { get; set; }
        public List<IntKeyAcademicPeriod> Results { get; set; }
    }
}
