using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("LifeEvents", Schema = StudentV2.SCHEMA)]
    public class StudentLifeEventsV2 : BaseModel
    {
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? BirthDate { get; set; }
        public bool? IsDeceased { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? DeathDate { get; set; }
        public string BirthCountry { get; set; }
        public string BirthCountryCode { get; set; }
    }
}
