using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wdstutopncdemog.Models;

[Table("StudentAthletics")]
public class StudentAthleticsRecord : FilteredStudentDataBase
{
    public bool IsAthlete { get; set; }
    
    [MaxLength(2000)]
    public string SportsCode1 { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string SportsCode2 { get; set; } = string.Empty;
    
    [MaxLength(2000)] 
    public string SportsCode3 { get; set; } = string.Empty;
}
