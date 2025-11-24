using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace wdhrtobmhubpers.Models
{
    [Table("StagedWorkerIds", Schema = "staging")]
    public class StagedWorkerIds
    {
        public int WorkerId { get; set; }
        public DateTimeOffset EffectiveDate { get; set; } = DateTimeOffset.Now;

        public string EffectiveReason { get; set; } = default!;
        public bool IsObsolete { get; set; } = false;
        public bool IsOverride { get; set; } = false;

        /// <summary>
        /// WuPeopleId, aka UniversalId
        /// </summary>
        public int? UniversalId { get; set; } = null;

    }
}
