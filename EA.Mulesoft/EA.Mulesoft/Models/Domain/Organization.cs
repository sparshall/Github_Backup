using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    [Table("Organizations", Schema = SCHEMA)]
    public class Organization
    {
        public const string SCHEMA = "eamorg";

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? AvailabilityDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? EffectiveDate { get; set; }

        public virtual Hierarchy Hierarchy { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? InactiveDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? LastUpdatedDateTime { get; set; }

        [JsonProperty("Leadership_Id")]
        public string LeadershipId { get; set; }

        [JsonProperty("Manager_Id")]
        public string ManagerId { get; set; }

        public string OrganizationCode { get; set; }

        [Key]
        [Required]
        [JsonProperty("Organization_Id")]
        public string OrganizationId { get; set; }

        public string OrganizationName { get; set; }

        public string OrganizationStatus { get; set; }

        public string OrganizationSubType { get; set; }

        public string OrganizationType { get; set; }
    }
}
