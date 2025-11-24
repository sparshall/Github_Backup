using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.FinancialProjects
{
    [Table("ProjectGroups", Schema = Project.SCHEMA)]
    public class ProjectGroups :BaseModel
    {
        public string ProjectGroup { get; set; }
        [JsonProperty("ProjectGroup_id")]
        public string ProjectGroupId { get; set; }
    }
}
