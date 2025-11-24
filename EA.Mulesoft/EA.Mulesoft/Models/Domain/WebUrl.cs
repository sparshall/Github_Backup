using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class WebUrl : BaseModel
    {
        [JsonProperty("WebURL")]
        public string Url { get; set; }
    }
}