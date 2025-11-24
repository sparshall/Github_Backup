using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class CostCenterHierarchyRequestOptions
    {
        /// <summary>
        /// Gets or sets a comma separated list of Cost_Center values used as inputs for the report.
        /// </summary>
        [JsonProperty("CostCenter_ID")]
        public string CostCenterId { get; set; }

        /// <summary>
        /// Get or sets a comma separated list of Cost_Center_Hierarchy values used as inputs for the report.
        /// </summary>
        [JsonProperty("Hierarchy_ID")]
        public string HierarchyId { get; set; }
    }
}
