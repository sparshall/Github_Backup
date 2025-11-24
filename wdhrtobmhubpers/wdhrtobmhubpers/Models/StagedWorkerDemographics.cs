using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace wdhrtobmhubpers.Models
{
    [Table("StagedWorkerDemographics", Schema = "staging")]
    public class StagedWorkerDemographics
    {
        public int WorkerId { get; set; }

        public DateTimeOffset EffectiveDate { get; set; } = DateTimeOffset.Now;

        public string EffectiveReason { get; set; } = default!;
        public bool IsObsolete { get; set; } = false;
        public bool IsOverride { get; set; } = false;

        public string? Prefix { get; set; } = null;
        public string? FirstName { get; set; } = null;
        public string? MiddleName { get; set; } = null;
        public string? LastName { get; set; } = null;
        public string? Suffix { get; set; } = null;

        public string? PreferredPrefix { get; set; } = null;
        public string? PreferredFirstName { get; set; } = null;
        public string? PreferredMiddleName { get; set; } = null;
        public string? PreferredLastName { get; set; } = null;
        public string? PreferredSuffix { get; set; } = null;

        public string? EMailAddress { get; set; } = null;
        public string? Campus { get; set; } = null;

    }
}
