using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wdstutopncdemog.Models;

[Table("StudentHousingRecords")]
public class StudentHousing : FilteredStudentDataBase
{
    public int OnCampusResidentFlag { get; set; }

    [MaxLength(2000)]
    public string Residence { get; set; } = string.Empty;

}
