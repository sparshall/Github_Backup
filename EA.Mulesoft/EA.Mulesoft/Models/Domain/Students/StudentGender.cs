using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Students
{
    [Table("Genders", Schema = Student.SCHEMA)]
    public class StudentGender : Gender
    {
    }
}
