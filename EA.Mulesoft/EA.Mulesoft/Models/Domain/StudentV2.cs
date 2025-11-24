using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EA.Mulesoft.Models.Domain.Students;
using EA.Mulesoft.Models.Domain.StudentsV2;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    [Table("StudentsV2", Schema = SCHEMA)]
    public class StudentV2
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamstudentV2";

        [Key]
        [JsonProperty("Student_id")]
        public string StudentId { get; set; }

        public string PersonType { get; set; }

        [JsonProperty("Universal_id")]
        public string UniversalId { get; set; }
        [JsonProperty("Badge_id")]
        public string BadgeId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string WUSTLKey { get; set; }
        public string WUSTLKeyStatus { get; set; }
        public string UserPrincipalName { get; set; }

        [JsonProperty("AcademicPerson_id")]
        public string AcademicPersonId { get; set; }

        public string AccountUserName { get; set; }
        public string PrimaryAffiliation { get; set; }
        public IList<StudentVisa> Visas { get; set; }

        public IList<StudentHousingAssignments> StudentHousingAssignments { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public StudentBiographicV2 Biographic { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public StudentContactV2 Contact { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public StudentDemographicV2 Demographic { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public StudentNameV2 Name { get; set; }

        [JsonProperty("GovernmentIDs", NullValueHandling = NullValueHandling.Ignore)]
        public IList<StudentGovernmentIdV2> GovernmentIds { get; set; }

        [JsonProperty("FinancialAidRecordforStudentData", NullValueHandling = NullValueHandling.Ignore)]
        public IList<FinancialAidRecordforStudentData> FinancialAidRecordforStudentData { get; set; }

        [JsonProperty("StudentFriendsandFamilyData", NullValueHandling = NullValueHandling.Ignore)]
        public IList<StudentFriendsandFamilyData> StudentFriendsandFamilyData { get; set; }

        public StudentProfile StudentProfile { get; set; }

    }
}
