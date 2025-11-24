using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class ISPRequestOptions : BaseRequestOptions
    {
        /// <summary>
        /// One or more comma separated ISP id values to return a specific list.
        /// </summary>
        [JsonProperty("ISP_id")]
        public string ISPId { get; set; }
    }
}

