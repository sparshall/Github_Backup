using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Students
{
    [Table("Name", Schema = Student.SCHEMA)]
    public class StudentName : Name
    {
    }
}
