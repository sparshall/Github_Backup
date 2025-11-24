using CsvHelper.Configuration.Attributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wdsectowdexam.Data
{
    [Table("ExamSourceRecord", Schema = "dbo")]
    public class ExamSourceRecord
    {
        [Key]
        [Ignore]
        public int ID { get; set; }
        [Name("Course Definition")]
        public string CourseDefinition { get; set; } = string.Empty;
        [Name("Course Owning AU Ref ID")]
        public string AURefID { get; set; } = string.Empty;
        [Name("Academic Period")]
        public string AcademicPeriod { get; set; } = string.Empty;
        [Name("Course Section Definition")]
        public string CourseSectionDefinition { get; set; } = string.Empty;
        [Name("Course Section Ref ID")]
        public string CourseSectionRefID { get; set; } = string.Empty;
        [Name("Course Ref ID")]
        public string CourseRefID { get; set; } = string.Empty;
        [Name("Course Section Listing Ref ID")]
        public string CourseSectionListingRefID { get; set; } = string.Empty;
        [Name("Course Subject Ref ID")]
        public string CourseSubjectRefID { get; set; } = string.Empty;
        [Name("Course Number")]
        public string CourseNumber { get; set; } = string.Empty;
        [Name("Course Section Number")]
        public string CourseSectionNumber { get; set; } = string.Empty;
        [Name("Academic Period Ref ID")]
        public string AcademicPeriodRefID { get; set; } = string.Empty;
        [Name("Meeting Day Pattern")]
        public string MeetingDayPattern { get; set; } = string.Empty;
        [Name("Meeting Pattern Start Time")]
        public string MeetingPatternStartTime { get; set; } = string.Empty;
        [Name("Formatted Military Start Time")]
        public string FormattedMilitaryStartTime { get; set; } = string.Empty;
        [Name("Meeting Pattern End Time")]
        public string MeetingPatternEndTime { get; set; } = string.Empty;
        [Name("Formatted Military End Time")]
        public string FormattedMilitaryEndTime { get; set; } = string.Empty;
        [Name("Formatted Day Pattern + Start Time + End Time")]
        public string FormattedDayPatterAndTime { get; set; } = string.Empty;
        [Name("Scheduled Assessment Type")]
        public string ScheduledAssessmentType { get; set; } = string.Empty;
        [Name("Scheduled Assessment Delivery Mode")]
        public string SchedueledAssessmentDeliveryMode { get; set; } = string.Empty;
        [Name("Scheduled Assessment Ref ID")]
        public string ScheduledAssessmentRefID { get; set; } = string.Empty;

        private sealed class ExamSourceRecordComparer : IEqualityComparer<ExamSourceRecord>
        {
            public bool Equals(ExamSourceRecord x, ExamSourceRecord y)
            {
                if (ReferenceEquals(x, y)) return true;
                if (ReferenceEquals(x, null)) return false;
                if (ReferenceEquals(y, null)) return false;
                if (x.GetType() != y.GetType()) return false;

                return x.ID == y.ID;
            }

            public int GetHashCode(ExamSourceRecord obj)
            {
                return $"{obj.ID}".GetHashCode();
            }
        }

        public static IEqualityComparer<ExamSourceRecord> Comparer { get; } = new ExamSourceRecordComparer();
    }
}
