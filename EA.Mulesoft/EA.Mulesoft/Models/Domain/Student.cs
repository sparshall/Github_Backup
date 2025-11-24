using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EA.Mulesoft.Models.Domain.Students;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    [Table("Students", Schema = SCHEMA)]
    public class Student
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamstudent";

        [Key]
        [JsonProperty("Student_id")]
        public string StudentId { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DateTimeOffset? ActivityDate { get; set; }

        [JsonProperty("Universal_id")]
        public string UniversalId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public StudentBiographic Biographic { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public StudentContact Contact { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public StudentDemographic Demographic { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public StudentName Name { get; set; }

        [JsonProperty("GovernmentIDs", NullValueHandling = NullValueHandling.Ignore)]
        public StudentGovernmentId GovernmentIds { get; set; }

        public string LastName { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string Suffix { get; set; }

        public string Prefix { get; set; }

        public string PreferredLastName { get; set; }

        public string PreferredFirstName { get; set; }

        public string PreferredMiddleName { get; set; }

        public string PreferredSuffix { get; set; }

        public string PreferredPrefix { get; set; }

        public string AcademicUnit { get; set; }

        public string PrimeDivCode { get; set; }

        public string PrimeDivName { get; set; }

        public string StudentTypeCode { get; set; }

        public string StudentTypeName { get; set; }

        public string EnrollmentStatus { get; set; }

        public string EmailAddr { get; set; }

        public string DoNotReleaseToDirectory { get; set; }

        public string AcademicLevel { get; set; }
    }
}
