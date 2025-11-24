using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public class Meta
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Include)]
        public int? PageNumber { get; set; } = 0;

        [JsonProperty(NullValueHandling = NullValueHandling.Include)]
        public int? TotalRecords { get; set; } = 0;

        [JsonProperty(NullValueHandling = NullValueHandling.Include)]
        public int? TotalPages { get; set; } = 0;

        [JsonProperty(NullValueHandling = NullValueHandling.Include)]
        public int? RecordsPerPage { get; set; } = 0;

        [JsonProperty(NullValueHandling = NullValueHandling.Include)]
        public int? ActualRecordsThisRequest { get; set; } = 0;
    }
}
