using System;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("GovernmentIds", Schema = StudentV2.SCHEMA)]
    public class StudentGovernmentIdV2 : BaseModel
    {
        [JsonProperty("IDNumber")]
        public string IdNumber { get; set; }

        [JsonProperty("IDNumber_SHA512", NullValueHandling = NullValueHandling.Ignore)]
        public string IdNumberHash { get; set; }

        [JsonProperty("IDType")]
        public string IdType { get; set; }

        [JsonProperty("SourceSystemIDValue", NullValueHandling = NullValueHandling.Ignore)]
        public string SourceSystemIDValue { get; set; }

        [JsonProperty("IssuingCountry", NullValueHandling = NullValueHandling.Ignore)]
        public string IssuingCountry { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? IssuedDate { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? ExpiryDate { get; set; }
    }
}
