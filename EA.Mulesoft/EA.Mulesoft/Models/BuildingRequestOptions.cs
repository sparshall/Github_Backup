using Newtonsoft.Json;
using System;
using System.ComponentModel;

namespace EA.Mulesoft.Models
{
    public class BuildingRequestOptions 
    {
        /// <summary>
        /// Only supports a single input value.  Values are case sensitive
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("Site")]
        public string Site { get; set; }

        /// <summary>
        /// Only supports a single input value.  Values are case sensitive
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("SpaceOffice")]
        public string SpaceOffice { get; set; }

        /// <summary>
        /// Only supports a single input value.  Values are one of: ACTIVE, FUTURE, PIPELINE, or REMOVED
        /// </summary>
        [DefaultValue("")]
        [JsonProperty("BuildingStatus")]
        public string BuildingStatus { get; set; }

        /// <summary>
        /// Provides buildings updated on or after the time provided.  
        /// </summary>
        [JsonProperty("delta_from")]
        public DateTimeOffset? DeltaFrom { get; set; }
    }
}