using System.ComponentModel.DataAnnotations;

namespace capapitobmhub.Models
{
    public class PhysOpsAcademicPeriodRow
    {
        [Key]
        public int ID { get; set; }

        public string? IntegrationKeyId { get; set; }
        public string? AcademicPeriodId { get; set; }
        public DateTimeOffset? StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
    }
}
