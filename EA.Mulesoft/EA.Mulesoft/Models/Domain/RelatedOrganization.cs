using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    [Table("RelatedOrganization", Schema = Organization.SCHEMA)]
    public class RelatedOrganization : BaseModel
    {
        [JsonProperty("Organization_id")]
        public string OrganizationId { get; set; }
    }
}
