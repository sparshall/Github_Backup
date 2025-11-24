using System;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public class BaseRequestOptions
    {
        [JsonProperty("Entry_Date")]
        public virtual DateTimeOffset? EntryDate { get; set; }

        public int? Page { get; set; } = 1;

        public int? Count { get; set; } = 100;

        [JsonProperty("tm_request")]
        public bool IncludeStatistics { get; set; }



    }
}