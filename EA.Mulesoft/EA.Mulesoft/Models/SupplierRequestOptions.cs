using System;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class SupplierRequestOptions
        : BaseRequestOptions
    {
        [JsonProperty("delta_from")]
        public DateTimeOffset? DeltaFrom { get; set; }

        [JsonProperty("delta_through")]
        public DateTimeOffset? DeltaTo { get; set; }

        [JsonProperty("DUNS_Number")]
        public string DUNSNumber { get; set; }

        public string StatusCode { get; set; }

        public string SupplierCategory { get; set; }

        public string SupplierGroup { get; set; }
    }
}