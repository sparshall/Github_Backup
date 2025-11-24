using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class PhoneNumber : BaseModel
    {
        public string CountryAccessCode { get; set; }

        public string AreaCityCode { get; set; }

        [JsonProperty("PhoneNumber")]
        public string Number { get; set; }

        public string Extension { get; set; }

        public string DeviceType { get; set; }

        public string PhoneType { get; set; }

        public string PhoneNumberFormatted { get; set; }

        public bool? PrimaryIndicator { get; set; } = false;

        public bool? PublicIndicator { get; set; } = false;
    }
}
