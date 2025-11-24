using System;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class CostCentersRequestOptions
        : BaseRequestOptions
    {
        [JsonProperty("delta_from")]
        public DateTimeOffset? DeltaFrom { get; set; }

        [JsonProperty("delta_through")]
        public DateTimeOffset? DeltaTo { get; set; }

        [JsonProperty("effective_date")]
        public DateTimeOffset? EffectiveDate { get; set; }

        [JsonProperty("Include_Hierarchy_Data")]
        public bool IncludeHierarchyData { get; set; }
    }
}
