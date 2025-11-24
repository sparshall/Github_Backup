using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Students
{
    [Table("PhoneNumbers", Schema = Student.SCHEMA)]
    public class StudentPhoneNumber : PhoneNumber
    {
    }
}
