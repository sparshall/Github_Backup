using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class Name : BaseModel
    {
        public string Prefix { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string Suffix { get; set; }

        public string PreferredPrefix { get; set; }

        public string PreferredFirstName { get; set; }

        public string PreferredMiddleName { get; set; }

        public string PreferredLastName { get; set; }

        public string PreferredSuffix { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ReportingName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Pronunciation { get; set; }
    }
}
