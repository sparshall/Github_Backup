using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.FinancialProjects
{
    [Table("BalancingWorktags", Schema = Project.SCHEMA)]
    public class BalancingWorktag : BaseModel
    {
        [JsonProperty("Worktag_id")]
        public string WorktagId { get; set; }
        public string WorktagType { get; set; }
        public string Description { get; set; }
    }
}
