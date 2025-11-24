using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace wdhrtobmhubpers.Models
{
    [Table("StagedWorkerProfilePosition", Schema = "staging")]
    public class StagedWorkerProfilePosition
    {
        public int WorkerId { get; set; }
        public DateTimeOffset EffectiveDate { get; set; } = DateTimeOffset.Now;
        public string PositionId { get; set; } = default!;

        public bool IsObsolete { get; set; } = false;
        public bool IsOverride { get; set; } = false;

        public int? PrimaryJobIndicator { get; set; } = null;
        public string? EmployeeType { get; set; } = null;
        public DateTimeOffset? JobEffectiveDate { get; set; } = null;
        public string? JobStatus { get; set; } = null;
        public decimal? JobFTE { get; set; } = null;
        public string? PayGroup { get; set; } = null;
        public DateTimeOffset? DisbursementPlanPeriodStartDate { get; set; } = null;
        public DateTimeOffset? DisbursementPlanPeriodEndDate { get; set; } = null;

    }
}
