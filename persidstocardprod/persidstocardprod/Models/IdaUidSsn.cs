using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace persidstocardprod.Models
{
    [Table("bgt_ida_uid_ssn")]
    public class IdaUidSsn
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int uss_id_no { get; set; }
        public int uss_uid_id_no { get; set; }
        public string? uss_ssn { get; set; } = null;
        public string? uss_obsolete { get; set; } = null; //Y or N
        public string? uss_original { get; set; } = null; //Y or N
        public string? uss_override { get; set; } = null; //Y or N
        public int? uss_sor_source_id { get; set; } = null;
        public DateTime? uss_orig_dt { get; set; } = null;
        public DateTime? uss_maint_dt { get; set; } = null;
        public int? uss_last_chg_id { get; set; } = null;
        public int? uss_last_chg_batch_id { get; set; } = null;




    }
}
