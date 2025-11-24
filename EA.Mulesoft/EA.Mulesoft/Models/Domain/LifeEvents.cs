using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain
{
    public class LifeEvents : BaseModel
    {
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? BirthDate { get; set; }

        public string BirthCountry { get; set; }

        public string BirthCountryCode { get; set; }

        public string BirthStateProvince { get; set; }

        public string BirthStateProvinceCode { get; set; }

        public string BirthPlace { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? DeathDate { get; set; }
    }
}
