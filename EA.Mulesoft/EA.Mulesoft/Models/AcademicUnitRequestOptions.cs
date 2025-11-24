using System;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class AcademicUnitRequestOptions
        : BaseRequestOptions
    {
        [JsonProperty("effective_date", NullValueHandling = NullValueHandling.Ignore)]
        public DateTimeOffset? EffectiveDate { get; set; }

        [JsonProperty("Include_Reference")]
        public bool IncludeReference { get; set; } = false;
    }
}
