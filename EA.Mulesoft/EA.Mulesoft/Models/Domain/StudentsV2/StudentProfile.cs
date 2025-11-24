using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("StudentProfile", Schema = StudentV2.SCHEMA)]
    public class StudentProfile : BaseModel
    {
        public bool FirstGenerationCollegeStudent { get; set; }
        public string PrimaryAcademicLevel_id { get; set; }
        public string PrimaryAcademicLevel { get; set; }
        public string PrimaryAcademicUnit_id { get; set; }
        public string PrimaryAcademicUnit { get; set; }
        [JsonProperty("PrimaryCoordinatingAU_id")]
        public string PrimaryCoordinatingAUId { get; set; }
        public string PrimaryCoordinatingAU { get; set; }
        [JsonProperty("PrimaryStudentProgramofStudy_id")]
        public string PrimaryStudentProgramofStudyId { get; set; }
        public string PrimaryStudentProgramofStudy { get; set; }
        [JsonProperty("PrimaryProgramofStudy_id")]
        public string PrimaryProgramofStudyId { get; set; }
        public string PrimaryProgramofStudy { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool IsCurrent { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool IsActive { get; set; }
        public bool IsEmployee { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? InactiveStatusDate { get; set; }
        [JsonProperty("LoadStatus_id")]
        public string LoadStatusId { get; set; }
        public string LoadStatus { get; set; }
        [JsonProperty("NextLoadStatus_id")]
        public string NextLoadStatusId { get; set; }
        public string NextLoadStatus { get; set; }
        public string ActiveCumGPA { get; set; }
        [JsonProperty("PrimaryAcademicRecord_id")]
        public string PrimaryAcademicRecordId { get; set; }
        public string PrimaryAcademicRecord { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? FirstAttendanceDate { get; set; }
        [JsonProperty("PrimarySchool_id")]
        public string PrimarySchoolId { get; set; }
        public string PrimarySchool { get; set; }
        public string PrimaryCampus { get; set; }
        [JsonProperty("ClassStanding_id")]
        public string ClassStandingId { get; set; }
        public string ClassStanding { get; set; }
        [JsonProperty("AcademicStanding_id")]
        public string AcademicStandingId { get; set; }
        public string AcademicStanding { get; set; }
        [JsonProperty("LastAcademicPeriod_id")]
        public string LastAcademicPeriodId { get; set; }
        public string LastAcademicPeriod { get; set; }
        public bool IncludeExternalDirectory { get; set; }
        public bool IncludeInternalDirectory { get; set; }
        [JsonProperty("GradSlate_id")]
        public string GradSlateId { get; set; }
        [JsonProperty("UnderGradSlate_id")]
        public string UnderGradSlateId { get; set; }
        [JsonProperty("AdmissionPros_id")]
        public string AdmissionProsId { get; set; }
        [JsonProperty("2U_id")]
        public string TwoUId { get; set; }
        [JsonProperty("AMP_id")]
        public string AMPId { get; set; }
        [JsonProperty("TerraDotta_id")]
        public string TerraDottaId { get; set; }
        public bool IsHealthSvcEligible { get; set; }
        public bool IsRemoteLearner { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? ConferralDate { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? StudentWithdrawalDate { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? InstitutionalWithdrawalDate { get; set; }
        [JsonProperty("InitStartAcademicPeriod_id")]
        public string InitStartAcademicPeriodId { get; set; }
        public string InitStartAcademicPeriod { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? InitStartDate { get; set; }
        [JsonProperty("InitProgramofStudy_id")]
        public string InitProgramofStudyId { get; set; }
        public string InitProgramofStudy { get; set; }
        [JsonProperty("InitAcademicUnit_id")]
        public string InitAcademicUnitId { get; set; }
        public string InitAcademicUnit { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? ApplicationDate { get; set; }
        [JsonProperty("ApplicantType_id")]
        public string ApplicantTypeId { get; set; }
        public string ApplicantType { get; set; }
    }
}
