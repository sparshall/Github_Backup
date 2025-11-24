using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("GiftResponsibleOrgs", Schema = BaseFinancial.SCHEMA)]
    public class GiftResponsibleOrg : BaseModel
    {
        public string OrganizationName { get; set; }

        [JsonProperty("Organization_id")]
        public string OrganizationId { get; set; }

        public string OrganizationType { get; set; }
    }
}
