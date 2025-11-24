using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Organizations
{
    [Table("WorktagDefault", Schema = Organization.SCHEMA)]
    public class WorktagDefault : BaseModel
    {
        [JsonProperty("Worktag_id")]
        public string WorktagId { get; set; }
    }
}
