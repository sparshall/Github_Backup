using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("StudentVisa", Schema = StudentV2.SCHEMA)]
    public class StudentVisa : BaseModel
    {
        public string Visa { get; set; }
    }
}
