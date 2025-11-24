namespace wdstutowusmfusion.Models
{
    public class IntKeyAcademicPeriod
    {
        public int Id { get; set; }
        public string IntegrationKeyId { get; set; }
        public string AcademicPeriodId { get; set; }
        public DateOnly Start_Date { get; set; }
        public DateOnly End_Date { get; set; }
        public string Created_by { get; set; }
        public DateTimeOffset? Created_on { get; set; }
        public string Updated_by { get; set; }
        public DateTimeOffset? Updated_on { get; set; }
    }
}
