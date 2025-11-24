using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    [Table("PersonIds", Schema = SCHEMA)]
    public partial class PersonId : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamperson";

        [JsonProperty("Universal_id")]
        public string UniversalId { get; set; }

        [JsonProperty("Worker_id")]
        public string WorkerId { get; set; }

        [JsonProperty("WUSTLKey")]
        public string WustlKey { get; set; }

        [JsonProperty("WUSTLKeyStatus")]
        public string WustlKeyStatus { get; set; }

        [JsonProperty("SIS_id")]
        public string SisId { get; set; }

        [JsonProperty("ADIS_id")]
        public string AdisId { get; set; }

        [JsonProperty("Credential_id")]
        public string CredentialId { get; set; }

        public string CampusAffiliation { get; set; }

        public string SchoolAffiliation { get; set; }

        public string DepartmentAffiliation { get; set; }



        public string CredentialType { get; set; }

        public string Prefix { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string PreferredFirstName { get; set; }

        public string Email { get; set; }

        /// <summary>
        /// Requires ADIS scope to access Alumni data. Currently known types include FACULTY, STAFF, AFFILIATE, FRIEND, STUDENT, ALUMNI. May be other possible types.
        /// </summary>
        public string PrimaryAffiliation { get; set; }

        [JsonProperty("CurrentEmployee")]
        public bool? IsCurrentEmployee { get; set; }

        [JsonProperty("CurrentStudent")]
        public bool? IsCurrentStudent { get; set; }

        public bool? IsAlum { get; set; }

        public string Status { get; set; }

        public string EmployeeType { get; set; }

        public string EmployeeRole { get; set; }

        /// <summary>
        /// Free-form date field with time. Not ISO-8601 compliant.
        /// </summary>
        public string StartAsNonCurrent { get; set; }

        public string JobTitle { get; set; }

        public string PersonType { get; set; }

        public string PhoneNumber { get; set; }

        /// <summary>
        /// Short string for legacy campus indicator. H=Danforth (Hill), M=Med School.
        /// </summary>
        public string EmployeeCampus { get; set; }

        public string PrimaryBuilding { get; set; }
        public string HRBuilding { get; set; }

        public string EmployeeDepartment { get; set; }

        public string CampusBox { get; set; }

        public string StudentPrimaryDivisionCode { get; set; }

        public string StudentPrimaryDivisionName { get; set; }

        public string StudentMajorProgram { get; set; }

        [JsonProperty("SupervisoryOrganization_id")]
        public string SupervisoryOrganizationId { get; set; }

        public string SupervisoryOrganizationName { get; set; }

        /// <summary>
        /// Free-form string field with date and sometimes time of the last change for the current record. Not ISO-8601 compliant.
        /// </summary>
        public string LastChange { get; set; }
    }
}
