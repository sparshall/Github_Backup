using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class GiftsRequestOptions
        : BaseRequestOptions
    {
        /// <summary>
        /// One or more comma separated gift id values to return a specific list.
        /// </summary>
        [JsonProperty("Gift_id")]
        public string GiftId { get; set; }
    }
}
