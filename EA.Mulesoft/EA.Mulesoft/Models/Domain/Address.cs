using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class Address : BaseModel
    {
        public string AddressType { get; set; }

        [JsonProperty("Address_id")]
        public string AddressId { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? AddressEffectiveDate { get; set; }

        public bool? DefaultedBusinessAddress { get; set; } = false;

        public bool? PrimaryIndicator { get; set; } = false;

        public bool? PublicIndicator { get; set; } = false;

        public string AddressLine1 { get; set; }

        public string AddressLine2 { get; set; }

        public string AddressLine3 { get; set; }

        public string AddressLine4 { get; set; }

        public string AddressLine5 { get; set; }

        public string City { get; set; }

        public string StateProvince { get; set; }

        public string StateProvinceCode { get; set; }

        public string PostalCode { get; set; }

        public string Country { get; set; }

        public string CountryCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TimeZone { get; set; }

        /*
         * @HACK! willisj 2020-02-14
         * EntityFrameworkCore issue #1,356,248,009:
         * Lists of strings (from the JSON response) cannot be stored as columns
         * and do not get mapped to tables, so an error is thrown. The solution
         * to this issue is to allow the JSON definition to serialize and
         * deserialize unchanged, but store the list as a delimited string.
         */
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [NotMapped]
        public IList<string> UsageData { get; set; } = new List<string>();
        [Column("UsageData")]
        public string UsageDataAsString
        {
            get { return string.Join(',', UsageData); }
            set { UsageData = value.Split(',').ToList(); }
        }
    }
}
