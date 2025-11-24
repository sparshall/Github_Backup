using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicSections
{
    [Table("AssigneeID", Schema = AcademicSection.SCHEMA)]
    public class AssigneeID : BaseModel
    {
        [JsonProperty("Person_id")]
        public string PersonId { get; set; }
        public string PersonIDType { get; set; }
    }
}
