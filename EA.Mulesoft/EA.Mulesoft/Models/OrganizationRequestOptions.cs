using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class OrganizationRequestOptions
        : BaseRequestOptions
    {
        public DateTimeOffset? DeltaFrom { get; set; }

        public DateTimeOffset? DeltaTo { get; set; }

        [JsonProperty("effective_date")]
        public DateTimeOffset? EffectiveDate { get; set; }

        [JsonProperty("Include_Hierarchy_Data")]
        public bool IncludeHierarchyData { get; set; } = false;

        public IList<OrganizationType> OrganizationType { get; set; }

        public bool UseBulkEndPoint { get; set; }
    }
}
