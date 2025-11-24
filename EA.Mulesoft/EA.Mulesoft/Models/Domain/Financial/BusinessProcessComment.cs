using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    public class BusinessProcessComment
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Comment { get; set; }

        [JsonProperty("Worker_id", NullValueHandling = NullValueHandling.Ignore)]
        public string WorkerId { get; set; }
    }
}
