using System.ComponentModel.DataAnnotations.Schema;

namespace wdstuinforpttopfinthub.Models
{

    [Table("INT1331_SupplementalStudentData")]
    public class SunrisePowerFaidsOutputItem : FileOutputItem
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
    }
}

