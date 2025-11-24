using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wdstutopncdemog.Models
{
    public interface IFilteredStudentData
    {
        public string StudentId { get; set; }
    }

    public class FilteredStudentDataBase : IFilteredStudentData
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        [MaxLength(2000)]
        public string StudentId { get; set; } = string.Empty;
    }
}
