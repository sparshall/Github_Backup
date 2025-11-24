using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using EA.Mulesoft.Models.Domain.AcademicSections;


namespace EA.Mulesoft.Models.Domain
{
    [Table("Sections", Schema = SCHEMA)]
    public class AcademicSection : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamacadsection";

        [JsonProperty("CourseSection_id")]
        public string CourseSectionId { get; set; }
        public string CourseSection { get; set; }

        [JsonProperty("Course_id")]
        public string CourseId { get; set; }
        public string CourseName { get; set; }

        [JsonProperty("OfferingStatus_id")]
        public string OfferingStatusId { get; set; }
        public IList<SectionAcademicUnit> SectionAcademicUnits { get; set; }
        public IList<SectionListing> SectionListings { get; set; }
        [JsonProperty("AcademicPeriod_id")]
        public string AcademicPeriodId { get; set; }
        public string AcademicPeriod { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string InstructionalFormat { get; set; }
        public string DeliveryMode { get; set; }
        public string Title { get; set; }
        public string AbbreviatedTitle { get; set; }

        [JsonProperty("CourseSpecialTopic_id")]
        public string CourseSpecialTopicId { get; set; }
        public string CourseSpecialTopic { get; set; }
        public string CIPCode { get; set; }
        public string UnitType { get; set; }
        public string MinimumUnits { get; set; }
        public string MaximumUnits { get; set; }
        public string PartialUnitIncrement { get; set; }
        public string ContactHours { get; set; }
        
        public IList<GradingBasis> GradingBases { get; set; }
        public bool GradedAnonymously { get; set; }
        public bool UnlimitedCapacity { get; set; }
        public int SectionCapacity { get; set; }
        public bool HasReservedCapacity { get; set; }
        public int WaitListCapacity { get; set; }
        public int ProjectedEnrollment { get; set; }
        public bool ManuallyManageWaitlistPromotion { get; set; }
        public bool Visible { get; set; }
        public string Description { get; set; }
        public string PrivateNotes { get; set; }
        public string PublicNotes { get; set; }
        public string BookstoreExternalURL { get; set; }
        public bool HasOtherCreditValues { get; set; }
        public bool OverrideMeetingPattern { get; set; }
        public IList<PublishedInstructorRole> PublishedInstructorRoles { get; set; }
        public string StudentEligibilityRule { get; set; }
        public IList<CourseTag> CourseTags { get; set; }
        //public IList<string> LearningOutcomes { get; set; }
        //public IList<string> Competencies { get; set; }
        public IList<InstructorRoleAssignment> InstructorRoleAssignments { get; set; }
        public IList<SectionComponent> SectionComponents { get; set; }
        public IList<CampusLocation> CampusLocations { get; set; }
    }

}
