using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace persidstocardprod.Models
{
    [Table("bgt_ida_eliot_formatted_name")]
    public class IdaEliotFormattedName
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdentNo { get; set; }
        public string EliotFormattedName { get; set; } = string.Empty;
    }
}
