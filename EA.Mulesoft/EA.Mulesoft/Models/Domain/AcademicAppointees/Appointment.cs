using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAppointees
{
    [Table("Appointment", Schema = AcademicAppointee.SCHEMA)]
    public class Appointment
    {
        public DateTimeOffset? AppointmentEndDate { get; set; }

        public string AppointmentId { get; set; }

        public string AppointmentIdentifierReference { get; set; }

        public DateTimeOffset? AppointmentStartDate { get; set; }

        public string AppointmentTitle { get; set; }

        public string AcademicUnitReference { get; set; }

        public string ConstructedTitle { get; set; }

        public string PositionId { get; set; }

        public string RankReference { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? RosterPercent { get; set; }

        public string TrackTypeReference { get; set; }

        public DateTimeOffset? TenureAwardDate { get; set; }

        public string TenureHomeReference { get; set; }

        public string TenureStatusReference { get; set; }
    }
}
