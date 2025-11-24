using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("CertificationData", Schema = Worker.SCHEMA)]
    public class CertificationData : BaseModel
    {
        public string CertificationId { get; set; }

        public string CredentialType { get; set; }

        public string Issuer { get; set; }

        public string IssuingCountry { get; set; }

        public string RestrictToCountryRegion { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? CredentialIssueDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? CredentialExpirationDate { get; set; }

        public bool? RenewalRequired { get; set; }

        public string RenewalPeriod { get; set; }
    }
}