using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicSections
{
    [Table("InstructorRoleAssignment", Schema = AcademicSection.SCHEMA)]
    public class InstructorRoleAssignment : BaseModel
    {
        [JsonProperty("AssignableOrganizationRole_id")]
        public string AssignableOrganizationRoleId { get; set; }
        public string AssignableOrganizationRole { get; set; }
        public IList<AssigneesToAdd> AssigneesToAdd { get; set; }
    }
}
