using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicSections
{
    [Table("AssigneesToAdd", Schema = AcademicSection.SCHEMA)]
    public class AssigneesToAdd : BaseModel
    {
            public string AssigneeName { get; set; }

            public IList<AssigneeID> AssigneeIDs { get; set; }
    }
}
