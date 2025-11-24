using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace persidstocardprod.Models
{
    [Table("bgt_ida_uid_name")]
    public class IdaUidName
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int un_id_no { get; set; }
        public int un_uid_id_no { get; set; }
        public string? un_name_type { get; set; } = null;
        public string? un_first_name { get; set; } = null;
        public string? un_middle_name { get; set; } = null;
        public string? un_last_name { get; set; } = null;
        public string? un_title { get; set; } = null;
        public string? un_suffix { get; set; } = null;
        public string? un_familar_name { get; set; } = null;
        public string? un_unified_name { get; set; } = null;
        public string? un_primary { get; set; } = null;//Y or N
        public string? un_use_unified_name { get; set; } = null;//Y or N
        public string? un_obsolete { get; set; } = null;//Y or N
        public string? un_override { get; set; } = null;//Y or N
        public int? un_sor_source_id { get; set; } = null;
        public DateTime? un_orig_dt { get; set; } = null;
        public DateTime? un_maint_dt { get; set; } = null;
        public int? un_last_chg_id { get; set; } = null;
        public int? un_last_chg_batch_id { get; set; } = null;

    }
}
