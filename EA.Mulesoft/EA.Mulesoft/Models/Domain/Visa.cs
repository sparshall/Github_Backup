using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain
{
    public class Visa : BaseModel
    {
        public string VisaNumber { get; set; }

        public string VisaType { get; set; }

        public string VisaCountry { get; set; }

        public string VisaPermitStatus { get; set; }

        public string VisaPermitDuration { get; set; }

        public string VisaPermitDurationType { get; set; }

        public string VisaIssuingAuthority { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? VisaIssueDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? VisaExpiryDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? VisaVerificationDate { get; set; }
    }
}
