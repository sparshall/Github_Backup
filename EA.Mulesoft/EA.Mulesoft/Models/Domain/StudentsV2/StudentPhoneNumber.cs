using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("PhoneNumbers", Schema = StudentV2.SCHEMA)]
    public class PhoneNumber : BaseModel
    {
        public string SourceSystemIDValue { get; set; }
        public string CountryAccessCode { get; set; }
        public string AreaCityCode { get; set; }

        [JsonProperty("PhoneNumber")]
        public string Number { get; set; }
        public string PhoneNumberFormatted { get; set; }
        public string Extension { get; set; }
        public string PhoneType { get; set; }
        public string DeviceType { get; set; }
        public bool PrimaryIndicator { get; set; }
        public string Visibility { get; set; }
    }
}
