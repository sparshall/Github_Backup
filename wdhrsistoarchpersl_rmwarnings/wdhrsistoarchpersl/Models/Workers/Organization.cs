using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Organization", Schema = Worker.SCHEMA)]
    public class Organization : BaseModel
    {
        [JsonProperty("Organization_Reference_ID")]
        public string OrganizationReferenceID { get; set; }

        [JsonProperty("Organization_Name")]
        public string OrganizationName { get; set; }

        [JsonProperty("Organization_Code")]
        public string OrganizationCode { get; set; }

        [JsonProperty("Organization_Type")]
        public string OrganizationType { get; set; }
    }
}