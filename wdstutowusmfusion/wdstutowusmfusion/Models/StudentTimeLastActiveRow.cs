using System.ComponentModel.DataAnnotations;

namespace wdstutowusmfusion.Models
{
    public class StudentTimeLastActiveRow
    {
        [Key]
        [StringLength(2000)]
        public string StudentId { get; set; }

        public DateTimeOffset TimeLastActive { get; set;}
    }
}
