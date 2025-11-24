using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wdstutopncdemog.Models;

[Table("StudentAcademicStatusCodes")]
public class StudentAcademicStatusCode : FilteredStudentDataBase
{
    [MaxLength(2000)]
    public string? AcademicStatusCode { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? AcademicPeriodId { get; set; } = string.Empty;

}
