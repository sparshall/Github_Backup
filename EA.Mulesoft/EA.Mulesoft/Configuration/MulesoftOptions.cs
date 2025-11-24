using Newtonsoft.Json;
using System.Dynamic;

namespace EA.Mulesoft.Configuration
{
    public class MulesoftOptions
    {
        [JsonProperty("authorization")]
        public Authorization Authorization { get; set; }

        [JsonProperty("baseUrlKey")]
        public string BaseUrlKey { get; set; }

        [JsonProperty("failedRequestRetryAttempts", NullValueHandling = NullValueHandling.Ignore)]
        public int? FailedRequestRetryAttempts { get; set; }

        [JsonProperty("retryErrorCodes")]
        public string RetryErrorCodes { get; set; }

        [JsonProperty("minRetryDelay", NullValueHandling = NullValueHandling.Ignore)]
        public int? MinRetryDelay { get; set; }

        [JsonProperty("maxRetryDelay", NullValueHandling = NullValueHandling.Ignore)]
        public int? MaxRetryDelay { get; set; }

        [JsonProperty("queryStringListSize", NullValueHandling = NullValueHandling.Ignore)]
        public int? QueryStringListSize { get; set; }

        [JsonProperty("scopeKey")]
        public string ScopeKey { get; set; }

        [JsonProperty("tokendelay")]
        public int TokenDelay { get; set; } = 500;
    }
}
