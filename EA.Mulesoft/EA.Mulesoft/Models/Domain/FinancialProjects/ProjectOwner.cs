using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.FinancialProjects
{
    [Table("ProjectOwners", Schema = Project.SCHEMA)]
    public class ProjectOwner : BaseModel
    {
        [JsonProperty("Worker_id")]
        public string WorkerId { get; set; }
        public string IdType { get; set; }
    }
}
