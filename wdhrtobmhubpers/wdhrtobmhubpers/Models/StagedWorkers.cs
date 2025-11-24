using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace wdhrtobmhubpers.Models
{
    [Table("StagedWorkers", Schema = "staging")]
    public class StagedWorkers
    {
        [Key]
        public int WorkerId { get; set; }
        public bool IsObsolete { get; set; } = false;
        public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.Now;

    }
}