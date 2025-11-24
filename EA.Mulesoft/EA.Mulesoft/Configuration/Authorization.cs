using Newtonsoft.Json;

namespace EA.Mulesoft.Configuration
{
    public class Authorization
    {
        /// <summary>
        /// Specifies the authority for token generation specific to Mulesoft, independent of the "AuthOptions" configuration of the consumer.
        /// </summary>
        /// <remarks>
        /// Right now this is a string value. The reason the JSON property is named "key"
        /// is because this will eventually be stored in KeyVault with all of the other secrets.
        /// </remarks>
        [JsonProperty("authorityKey")]
        public string AuthorityKey { get; set; }

        [JsonProperty("clientIdKey")]
        public string ClientIdKey { get; set; }

        [JsonProperty("secretKey")]
        public string SecretKey { get; set; }
    }
}
