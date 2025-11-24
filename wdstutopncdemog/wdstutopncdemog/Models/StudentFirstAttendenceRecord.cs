using System.ComponentModel.DataAnnotations.Schema;

namespace wdstutopncdemog.Models
{
    [Table("StudentFirstAttendenceRecords")]
    public class StudentFirstAttendenceRecord : FilteredStudentDataBase
    {
        public DateTime FirstAttendanceDate { get; set; }
    }
}
