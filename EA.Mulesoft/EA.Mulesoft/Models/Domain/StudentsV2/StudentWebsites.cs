using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("StudentWebsite", Schema = StudentV2.SCHEMA)]
    public class StudentWebsite : BaseModel
    {
        public string Site { get; set; }
    }
}
