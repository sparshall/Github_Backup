using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public class Links
    {
        [JsonProperty("next")]
        public string Next { get; set; }

        [JsonProperty("prev")]
        public string Previous { get; set; }
    }
}
