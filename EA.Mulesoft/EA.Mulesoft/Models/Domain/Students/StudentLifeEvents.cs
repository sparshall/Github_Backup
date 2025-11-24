using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Students
{
    [Table("LifeEvents", Schema = Student.SCHEMA)]
    public class StudentLifeEvents : LifeEvents
    {
    }
}
