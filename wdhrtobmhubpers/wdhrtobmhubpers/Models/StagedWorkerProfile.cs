using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace wdhrtobmhubpers.Models
{
    [Table("StagedWorkerProfile", Schema = "staging")]
    public class StagedWorkerProfile
    {
        public int WorkerId { get; set; }
        public DateTimeOffset EffectiveDate { get; set; } = DateTimeOffset.Now;

        public string EffectiveReason { get; set; } = default!;
        public bool IsObsolete { get; set; } = false;
        public bool IsOverride { get; set; } = false;

        public string? Status { get; set; } = null;
        public string? WorkerType { get; set; } = null;
        public string? CostCenterHierarchyRollup { get; set; } = null;
        public string? WorkerPrimaryPositionType { get; set; } = null;

    }
}
