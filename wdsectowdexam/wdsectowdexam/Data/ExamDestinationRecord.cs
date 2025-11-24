using System.ComponentModel;

namespace wdsectowdexam.Data
{
    public class ExamDestinationRecord
    {
        [DisplayName("Spreadsheet Key")]
        public int SpreadsheetKey { get; set; }
        [DisplayName("ID")]
        public string ScheduledAssessmentRefID { get; set; } = string.Empty;
        [DisplayName("Section Ref ID")]
        public string SectionRefID { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        [DisplayName("Start Time")]
        public string StartTime { get; set; } = string.Empty;
        [DisplayName("End Time")]
        public string EndTime { get; set; } = string.Empty;
        [DisplayName("Course Assessment Type")]
        public string CourseAssessmentType { get; set; } = string.Empty;
    }
}
