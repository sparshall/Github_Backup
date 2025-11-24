using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class MaritalStatus : BaseModel
    {
        [JsonProperty("MaritalStatus")]
        public string Status { get; set; }
    }
}
