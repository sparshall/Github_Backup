using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("StudentHousingAssignments", Schema = StudentV2.SCHEMA)]
    public class StudentHousingAssignments : BaseModel
    {
        public string HouseAssignment { get; set; }
    }
}
