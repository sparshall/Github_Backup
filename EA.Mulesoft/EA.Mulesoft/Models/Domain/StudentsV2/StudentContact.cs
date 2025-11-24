using EA.Mulesoft.Models.Domain.StudentsV2;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("Contact", Schema = StudentV2.SCHEMA)]
    public class StudentContactV2 : BaseModel
    {
        public IList<StudentAddressV2> Addresses { get; set; }

        public IList<StudentEmailV2> EmailAddresses { get; set; }

        public IList<PhoneNumber> PhoneNumbers { get; set; }

        public IList<StudentWebsite> Websites { get; set; }
    }
}
