using System;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class GovernmentId : BaseModel
    {
        [JsonProperty("IDNumber")]
        public string IdNumber { get; set; }

        [JsonProperty("IDType")]
        public string IdType { get; set; }

        public string IssuingCountry { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? IssuedDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? ExpiryDate { get; set; }
    }
}
