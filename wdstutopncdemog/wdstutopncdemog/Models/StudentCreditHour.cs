using System.ComponentModel.DataAnnotations.Schema;

namespace wdstutopncdemog.Models;

[Table("StudentCreditHours")]
public class StudentCreditHour : FilteredStudentDataBase
{
    public decimal? CreditHours { get; set; }
}
