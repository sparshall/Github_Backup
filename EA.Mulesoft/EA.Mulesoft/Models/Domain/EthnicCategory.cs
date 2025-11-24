using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class EthnicCategory : BaseModel
    {
        [JsonProperty("EthnicCategory")]
        public string Category { get; set; }
    }
}
