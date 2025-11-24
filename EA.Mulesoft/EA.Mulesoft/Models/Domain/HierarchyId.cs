using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    [Table("HierarchyIDs", Schema = Organization.SCHEMA)]
    public class HierarchyId : BaseModel
    {
        [JsonProperty("Organization_id")]
        [JsonRequired]
        public string OrganizationId { get; set; }
    }
}
