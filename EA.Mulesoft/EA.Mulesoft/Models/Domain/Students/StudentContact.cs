using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Students
{
    [Table("Contact", Schema = Student.SCHEMA)]
    public class StudentContact : BaseModel
    {
        public IList<StudentAddress> Addresses { get; set; }

        public StudentEmail EmailAddresses { get; set; }

        public IList<StudentPhoneNumber> PhoneNumbers { get; set; }
    }
}
