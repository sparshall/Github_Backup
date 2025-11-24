using EA.Mulesoft.Models.Domain.AcademicPrograms;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain
{
    [Table("AcademicPrograms", Schema = SCHEMA)]
    public class AcademicProgram : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamprogram";

        [JsonProperty("ProgramOfStudy_id")]
        public string ProgramOfStudyId { get; set; }
        public string ProgramOfStudy { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? EffectiveDate { get; set; }
        [JsonProperty("ProgramOfStudyType_id")]
        public string ProgramOfStudyTypeId { get; set; }
        public string ProgramOfStudyType { get; set; }
        public int ProgramMinimumCourseworkCreditHours { get; set; }
        public int ProgramMinimumCourseworkClockHours { get; set; }
        public int ProgramDurationWeeks { get; set; }
        public int PrgramDurationMonths { get; set; }
        public int ProgramDurationYears { get; set; }
        public string ProgramOfStudyCode { get; set; }
        public string PrimaryProgramOfStudy { get; set; }
        public string SecondaryProgramOfStudy { get; set; }
        public string ParentProgramOfStudy { get; set; }
        public string ProgramName { get; set; }
        public bool ExcludeProgramOfStudyFromNationStudentClearinghouseReporting { get; set; }
        public bool ExcludeStudentsInProgramOfStudyFromNationalStudentClearinghouseReporting { get; set; }
        public string CIPCode { get; set; }
        public IList<EducationalTaxonomyCodes> EducationalTaxonomyCodes { get; set; }
        public IList<AllowedLocation> AllowedLocations { get; set; }
        public IList<AllowedApplicantType> AllowedApplicantTypes { get; set; }
        public bool AdmissionResponseNotRequired { get; set; }
        public bool FastPathEnabled { get; set; }
        public bool IncludeTypeInName { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? FirstEntryDate { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? LastEntryDate { get; set; }
        [JsonProperty("AcademicLevel_id")]
        public string AcademicLevelId { get; set; }
        public string AcademicLevel { get; set; }
        [JsonProperty("AcademicUnit_id")]
        public string AcademicUnitId { get; set; }
        public string AcademicUnit { get; set; }
        [JsonProperty("CoordinatingAcademicUnit_id")]
        public string CoordinatingAcademicUnitId { get; set; }
        public string CoordinatingAcademicUnit { get; set; }
        public bool RouteByCoordinatingAcademicUnit { get; set; }
        public bool RouteByOwningAcademicUnit { get; set; }
        public bool ProgramFocusRequired { get; set; }
        public bool EvaluateAcademicRequirementsPriorToProgramChange { get; set; }
        public IList<ProgramArea> ProgramAreas { get; set; }
        public bool GrantSingleCredential { get; set; }
        public IList<DefaultCredential> DefaultCredentials { get; set; }
        public IList<OtherAvailableCredential> OtherAvailableCredentials { get; set; }
        public IList<AddableConfiguration> AddableConfigurations { get; set; }
        public IList<DeclarativeConfiguration> DeclarativeConfigurations { get; set; }
    }
}
