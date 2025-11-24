using System;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class CostCenterWorktagsRequestOptions
        : BaseRequestOptions
    {
        [JsonProperty("delta_from")]
        public DateTimeOffset? DeltaFrom { get; set; }

        [JsonProperty("delta_through")]
        public DateTimeOffset? DeltaTo { get; set; }

        [JsonProperty("Include_Reference")]
        public bool IncludeReference { get; set; } = false;

        [JsonProperty("Include_SimpleCostCenterData")]
        public bool IncludeSimpleCostCenterData { get; set; } = false;
    }
}
