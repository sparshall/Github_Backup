using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("Appointment", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateAppointment
    {
        [Key]
        public string Appointment_id { get; set; }

        public string Title { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset StartDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DateTimeOffset? EndDate { get; set; }

        [JsonProperty("AcademicUnit_ID")]
        public string AcademicUnitId { get; set; }

        [JsonProperty("AcademicUnit_Name")]
        public string AcademicUnitName { get; set; }

        [JsonProperty("AcademicUnit_Code")]
        public string AcademicUnitCode { get; set; }

        public string TrackType { get; set; }

        public string TrackType_id { get; set; }

        public string Reason { get; set; }

        [JsonProperty("Reason_id")]
        public string ReasonId { get; set; }

        public string PrimaryIndicator { get; set; } //true false

        public string AppointmentIdentifier { get; set; }

        public string AppointmentIdentifierDesc { get; set; }
    }
}
