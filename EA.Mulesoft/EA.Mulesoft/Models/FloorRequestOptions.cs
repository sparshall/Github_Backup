using Newtonsoft.Json;
using System;
using System.ComponentModel;

namespace EA.Mulesoft.Models
{
    public class FloorRequestOptions
    {
        /// <summary>
        /// Provides records changed on or since this date/time.  
        /// </summary>
        [JsonProperty("delta_from")]
        public DateTimeOffset? DeltaFrom { get; set; }
    }
}
