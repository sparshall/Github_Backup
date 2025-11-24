using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Students
{
    [Table("MaritalStatus", Schema = Student.SCHEMA)]
    public class StudentMaritalStatus : MaritalStatus
    {
    }
}
