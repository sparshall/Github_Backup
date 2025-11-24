using System;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public class Statistics
    {
        [JsonProperty("workdayRespSize", NullValueHandling = NullValueHandling.Ignore)]
        //[JsonProperty("workdayRespSize")]
        public long WorkdayResponseSize { get; set; }

        [JsonProperty("timings")]
        public Timings Timings { get; set; }
    }

    public class Timings
    {
        [JsonProperty("request")]
        public long Request { get; set; }

        [JsonProperty("api_start")]
        public DateTime ApiStart { get; set; }

        [JsonProperty("wd_start")]
        public DateTime WorkdayStart { get; set; }

        [JsonProperty("wd_finish")]
        public DateTime WorkdayFinish { get; set; }

        [JsonProperty("api_finish")]
        public DateTime ApiFinish { get; set; }

        [JsonProperty("workdayElapsed")]
        public string WorkdayElapsed { get; set; }

        [JsonProperty("apiOtherElapsed")]
        public string ApiOtherElapsed { get; set; }

        [JsonProperty("apiParsingElapsed")]
        public string ApiParsingElapsed { get; set; }
    }
}
