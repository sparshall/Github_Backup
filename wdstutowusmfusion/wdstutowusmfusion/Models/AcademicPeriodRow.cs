using System.ComponentModel.DataAnnotations;

namespace wdstutowusmfusion.Models
{
    public class AcademicPeriodRow
    {

        public string? IntegrationKeyId { get; set; }
        public string? AcademicPeriodId { get; set; }
        public DateTimeOffset? StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
    }
}
