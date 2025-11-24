using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Organizations
{
    [Table("CostCenterHierarchy", Schema = Organization.SCHEMA)]
    public class CostCenterHierarchy : BaseModel
    {
        public const string SCHEMA = "eamcostctr";

        public string CostCenter { get; set; }

        public string CostCenterHierarchyRollup { get; set; }

        public string CostCenterHierarchyRollupDesc { get; set; }

        [JsonProperty("CostCenter_id")]
        public string CostCenterId { get; set; }

        public CostCenterHierarchyAttributes Hierarchy { get; set; }

        [JsonProperty("Subtype")]
        public string SubType { get; set; }

        public string SuperiorOrganizationName { get; set; }
    }
}
