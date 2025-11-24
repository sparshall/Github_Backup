using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Students
{
    [Table("Demographic", Schema = Student.SCHEMA)]
    public class StudentDemographic : BaseModel
    {
        public StudentMaritalStatus MaritalStatus { get; set; }
    }
}
