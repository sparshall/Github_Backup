using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Students
{
    [Table("Biographic", Schema = Student.SCHEMA)]
    public class StudentBiographic : BaseModel
    {
        public StudentGender Genders { get; set; }

        public StudentLifeEvents LifeEvents { get; set; }
    }
}
