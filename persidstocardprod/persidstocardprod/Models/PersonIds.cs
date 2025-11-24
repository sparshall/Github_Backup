using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace persidstocardprod.Models
{
    [Table("bgt_person_ids")]
    public class PersonIds
    {
        [Key]
        public int pid_id_no { get; set; }
        public int pid_uid { get; set; }
        public string? pid_id_type { get; set; } = string.Empty;
        public string? pid_username { get; set; } = string.Empty;
        public string? pid_is_primary { get; set; } = "N";
        public DateTime? pid_create_dt { get; set; }
    }
}
