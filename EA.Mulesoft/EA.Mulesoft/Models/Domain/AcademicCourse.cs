using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using EA.Mulesoft.Models.Domain.AcademicCourses;

namespace EA.Mulesoft.Models.Domain
{
    [Table("Courses", Schema = SCHEMA)]
    public class AcademicCourse : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamacadcourse";

        [JsonProperty("Course_id")]
        public string CourseId { get; set; }
        public string FirstAvailable { get; set; }
        public string LastAvailable { get; set; }
        public string EffectiveDate { get; set; }
        public string CourseTitle { get; set; }
        public string CourseTitleAbbr { get; set; }
        public bool SpecialTopicsCourse { get; set; }

        [JsonProperty("AcademicLevel_id")]
        public string AcademicLevelId { get; set; }
        public string AcademicLevel { get; set; }
        public IList<AcademicCourseUnit> AcademicUnits { get; set; }
        public IList<AcademicListing> Listings { get; set; }
        public bool HasOtherCreditValues { get; set; }
        public IList<AcademicPeriodsOffered> PeriodsOffered { get; set; }
        public IList<DefaultGradingBasis> DefaultGradingBases { get; set; }
        public string UnitType { get; set; }

        [JsonProperty("UnitType_id")]
        public string UnitTypeId { get; set; }
        public string MinimumUnits { get; set; }
        public string MaximumUnits { get; set; }
        public string PartialUnitIncrement { get; set; }
        public bool Repeatable { get; set; }
        public bool ConcurrentlyRepeatable { get; set; }
        public int RepeatMaximumAttempts { get; set; }
        public int RepeatMaximumUnits { get; set; }
        public int ContactHours { get; set; }
        public string GradedAnonymously { get; set; }

        [JsonProperty("StudentEligibilityRule_id")]
        public string StudentEligibilityRuleId { get; set; }
        public string StudentEligibilityRuleName { get; set; }
        public string PublicNotes { get; set; }
        public string PrivateNotes { get; set; }
        public bool HideCourse { get; set; }
        public bool UnlimitedCapacity { get; set; }
        public int DefaultSectionCapacity { get; set; }
        public int DefaultWaitListCapacity { get; set; }
        public int DefaultProjectedEnrollment { get; set; }
        public bool DefaultManuallyManageWaitlistPromotion { get; set; }
        public string CIPCode { get; set; }
        public string Description { get; set; }
        public IList<AcademicCourseComponents> CourseComponents { get; set; }
        public string SectionOverridesAllowed { get; set; }
        public bool AutoGenerateSectionNumbers { get; set; }
        public bool StudentCourseLocationRequired { get; set; }
        public IList<CourseTag> CourseTags { get; set; }
    }
}
