using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace persidstocardprod.Models
{
    [Table("bgt_wupeopleid_xref")]
    public class WupeopleidXref
    {
        [Key]
        public int xrefId { get; set; } = 0;
        public int wuPeopleID { get; set; }
        public string? primaryRole { get; set; } = null;
        public string? hrId { get; set; } = null;
        public string? sisId { get; set; } = null;
        public string? adisId { get; set; } = null;
    }
}
