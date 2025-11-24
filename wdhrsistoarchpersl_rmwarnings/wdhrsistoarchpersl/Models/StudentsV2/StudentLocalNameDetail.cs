using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("LocalNameDetail", Schema = StudentV2.SCHEMA)]
    public class LocalNameDetail : BaseModel
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string SecondaryLastName { get; set; }
        public string FirstName2 { get; set; }
        public string MiddleName2 { get; set; }
        public string LastName2 { get; set; }
        public string SecondaryLastName2 { get; set; }
    }
}
