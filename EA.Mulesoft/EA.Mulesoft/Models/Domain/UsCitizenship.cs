using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class UsCitizenship : BaseModel
    {
        /// <summary>
        /// NOTE: This value will always be null from Mulesoft
        /// </summary>
        [JsonProperty("USCitizen", NullValueHandling = NullValueHandling.Ignore)]
        public bool? UsCitizen { get; set; }
    }
}