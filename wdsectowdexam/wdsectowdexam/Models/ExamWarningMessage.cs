using wdsectowdexam.Data;

namespace wdsectowdexam.Models
{
    public class EmailWarningMessage
    {
        public string AcademicPeriodRefID { get; set; } = string.Empty;
        public string SectionRefID { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
        public string Resolution { get; set; } = string.Empty;

        public static EmailWarningMessage Transform(ExamSourceRecord value, bool hasMultipleMeetingPattern = false)
        {
            return new EmailWarningMessage
            {
                AcademicPeriodRefID = value.AcademicPeriodRefID,
                SectionRefID = value.CourseSectionRefID,
                ErrorMessage = hasMultipleMeetingPattern ? "Sections with multiple meeting patterns cannot have final exam dates and times assigned by this process."
                                            : "Section not recognized as a block exam course or as having a valid meeting pattern.",
                Resolution = hasMultipleMeetingPattern ? "Verify/update meeting patterns, assessment type, and/or manually assign a final exam date and time, as appropriate."
                                        : "Verify the section against the mapping tables for block exam courses and meeting patterns. Verify/update the assessment type and/or manually assign a final exam date and time, if appropriate. Reach out to Prod/Ops if the block exam courses or meeting pattern mapping tables need to be revised."
            };
        }
    }
}