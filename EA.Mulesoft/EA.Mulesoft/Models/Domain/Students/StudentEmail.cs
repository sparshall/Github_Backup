using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Students
{
    [Table("Emails", Schema = Student.SCHEMA)]
    public class StudentEmail : Email
    {
    }
}
