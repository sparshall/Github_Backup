using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.FinancialGrants
{
    [Table("Grants", Schema = SCHEMA)]
    public class Grant : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamfingrant";

        [JsonProperty("Grant_id")]
        public string GrantId { get; set; }
        public string GrantName { get; set; }
        public bool Status { get; set; }
        public string GrantHierarchy_id { get; set; }
        public bool IncludeGrantIDinName { get; set; }
        public List<WorkTag> WorkTags { get; set; }
    }
}
