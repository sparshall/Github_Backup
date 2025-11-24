using System.ComponentModel.DataAnnotations.Schema;

namespace wdstuinforpttopfinthub.Models;

[Table("DbInputItems", Schema = "FileInput")]
public class IntDbInputItem : FileInputItem
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID { get; set; }
}
