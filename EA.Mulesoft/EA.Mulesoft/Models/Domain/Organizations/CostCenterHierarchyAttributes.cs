using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Organizations
{
    [Table("CostCenterHierarchyAttributes", Schema = Organization.SCHEMA)]
    public class CostCenterHierarchyAttributes : BaseModel
    {
        [JsonProperty("Hierarchy_1")]
        public string Hierarchy1 { get; set; }

        [JsonProperty("Hierarchy_1_id")]
        public string Hierarchy1Id { get; set; }

        [JsonProperty("Hierarchy_2")]
        public string Hierarchy2 { get; set; }

        [JsonProperty("Hierarchy_2_id")]
        public string Hierarchy2Id { get; set; }

        [JsonProperty("Hierarchy_3")]
        public string Hierarchy3 { get; set; }

        [JsonProperty("Hierarchy_3_id")]
        public string Hierarchy3Id { get; set; }

        [JsonProperty("Hierarchy_4")]
        public string Hierarchy4 { get; set; }

        [JsonProperty("Hierarchy_4_id")]
        public string Hierarchy4Id { get; set; }

        [JsonProperty("Hierarchy_5")]
        public string Hierarchy5 { get; set; }

        [JsonProperty("Hierarchy_5_id")]
        public string Hierarchy5Id { get; set; }

        [JsonProperty("Hierarchy_6")]
        public string Hierarchy6 { get; set; }

        [JsonProperty("Hierarchy_6_id")]
        public string Hierarchy6Id { get; set; }

        [JsonProperty("Hierarchy_7")]
        public string Hierarchy7 { get; set; }

        [JsonProperty("Hierarchy_7_id")]
        public string Hierarchy7Id { get; set; }

        [JsonProperty("Hierarchy_8")]
        public string Hierarchy8 { get; set; }

        [JsonProperty("Hierarchy_8_id")]
        public string Hierarchy8Id { get; set; }
    }
}
