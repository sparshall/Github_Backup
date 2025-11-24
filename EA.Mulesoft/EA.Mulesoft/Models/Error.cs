using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public class Error
    {
        [JsonProperty("detail")]
        public string Detail { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }
    }
}
