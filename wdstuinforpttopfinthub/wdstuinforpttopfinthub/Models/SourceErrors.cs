using System.ComponentModel.DataAnnotations.Schema;

namespace wdstuinforpttopfinthub.Models
{
    [Table("SourceErrors", Schema ="FileInput")]
    public class SourceError
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        public string Value { get; set; } = string.Empty;
    }
}
