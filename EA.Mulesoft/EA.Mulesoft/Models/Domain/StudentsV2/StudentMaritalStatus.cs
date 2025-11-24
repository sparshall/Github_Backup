using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("MaritalStatus", Schema = StudentV2.SCHEMA)]
    public class StudentMaritalStatusV2 : MaritalStatus
    {
    }
}
