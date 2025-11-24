using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Students
{
    [Table("Addresses", Schema = Student.SCHEMA)]
    public class StudentAddress : Address
    {
    }
}
