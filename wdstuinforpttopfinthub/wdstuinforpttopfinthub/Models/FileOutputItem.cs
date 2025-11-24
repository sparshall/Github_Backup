namespace wdstuinforpttopfinthub.Models
{
    public class FileOutputItem
    {
        public long? UniversalID { get; set; }
        public string? StudentID { get; set; }
        public string? LastName { get; set; }
        public string? FirstName { get; set; }
        public string? CurrentStandardAcademicPeriod { get; set; }
        public decimal? LifetimeCredits { get; set; }
        public string? FallLoadStatusProcessing { get; set; }
        public string? FallLoadStatusActual { get; set; }
        public string? SpringLoadStatusProcessing { get; set; }
        public string? SpringLoadStatusActual { get; set; }
        public string? SummerLoadStatusProcessing { get; set; }
        public string? SummerLoadStatusActual { get; set; }
        public string? MedicineYearLoadStatusProcessing { get; set; }
        public string? MedicineYearLoadStatusActual { get; set; }
        public string? POE1_6YearinSchool { get; set; }
        public decimal? Fall1HoursEnrolled { get; set; }
        public decimal? Fall2HoursEnrolled { get; set; }
        public decimal? FallTotalHoursEnrolled { get; set; }
        public decimal? Spring1HoursEnrolled { get; set; }
        public decimal? Spring2HoursEnrolled { get; set; }
        public decimal? SpringTotalHoursEnrolled { get; set; }
        public decimal? Summer1 { get; set; }
        public decimal? Summer2 { get; set; }
        public decimal? Summer3 { get; set; }
        public decimal? Summer4 { get; set; }
        public decimal? Summer5 { get; set; }
        public decimal? SummerOthers { get; set; }
        public decimal? SummerTotalHoursEnrolled { get; set; }
        public DateTime? SummerActualStartDate { get; set; }
        public decimal? AcademicPeriodTotalHours { get; set; }
        public decimal? CumulativeHours { get; set; }
        public decimal? CumulativeGPA { get; set; }
        public string? SatisfactoryAcademicProgress { get; set; }
        public DateTime? GradActualGraduationDate { get; set; }
        public DateTime? UndergradActualGraduationDate { get; set; }
        public DateTime? DateStudentWithdrew { get; set; }
        public DateTime? DateSchoolDeterminedStudentWithdrew { get; set; }
        public DateTime? DateStudentSuspended { get; set; }
        public DateTime? DateSchoolDeterminedStudentSuspended { get; set; }
        public DateTime? StudentLeaveDate { get; set; }
        public DateTime? DateSchoolDeterminedStudentLeave { get; set; }
        public decimal? FallTuitionFee { get; set; }
        public decimal? FallHealthFee { get; set; }
        public decimal? SpringTuitionFee { get; set; }
        public decimal? SpringHealthFee { get; set; }
        public decimal? SummerTuitionFee { get; set; }
        public decimal? Summer_Health_Fee { get; set; }
        public decimal? AcademicPeriodTuitionTotalFee { get; set; }
        public decimal? AcademicPeriodHealthTotalFee { get; set; }
        public string? EMBACohort { get; set; }
        public bool? IsInMedSchool { get; set; }
        public decimal? MedicineYearCredits { get; set; }
        public bool? IsCurrentWUEmployee { get; set; }
        public DateTime? ExpectedGraduationDate { get; set; }
        public string? ApplicantType { get; set; }
        public string? ClassStanding { get; set; }
        public string? FirstAcademicPeriodfortheAcademicRecord { get; set; }
        public DateTime? MaintenanceDate { get; set; }

    }
}
