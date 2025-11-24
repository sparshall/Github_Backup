using System.ComponentModel.DataAnnotations.Schema;

namespace wdstuinforpttopfinthub.Models
{
    [Table("DbOutputItems", Schema = "Transform")]
    public class IntDbOutputItem : FileOutputItem
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
    }
}
