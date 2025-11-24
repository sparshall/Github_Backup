using System.ComponentModel.DataAnnotations;

namespace wdstuinforpttopfinthub.Models;

public class FileInputModel
{

    public long UniversalID { get; set; }

    public int StudentID { get; set; }

    [MaxLength(4000)]
    public string? LastName { get; set; }

    [MaxLength(4000)]
    public string? FirstName { get; set; }

    [MaxLength(4000)]
    public string? CurrentStandardAcademicPeriod { get; set; }

    public decimal LifetimeCredits { get; set; }

    [MaxLength(4000)]
    public string? FallLoadStatusProcessing { get; set; }

    [MaxLength(4000)]
    public string? FallLoadStatusActual { get; set; }

    [MaxLength(4000)]
    public string? SpringLoadStatusProcessing { get; set; }

    [MaxLength(4000)]
    public string? SpringLoadStatusActual { get; set; }

    [MaxLength(4000)]
    public string? SummerLoadStatusProcessing { get; set; }

    [MaxLength(4000)]
    public string? SummerLoadStatusActual { get; set; }

    [MaxLength(4000)]
    public string? MedicineYearLoadStatusProcessing { get; set; }

    [MaxLength(4000)]
    public string? MedicineYearLoadStatusActual { get; set; }

    [MaxLength(4000)]
    public string? POE1_6YearinSchool { get; set; }

    public decimal Fall1HoursEnrolled { get; set; }

    public decimal Fall2HoursEnrolled { get; set; }

    public decimal FallTotalHoursEnrolled { get; set; }

    public decimal Spring1HoursEnrolled { get; set; }

    public decimal Spring2HoursEnrolled { get; set; }

    public decimal? SpringTotalHoursEnrolled { get; set; }

    public decimal Summer1 { get; set; }

    public decimal Summer2 { get; set; }

    public decimal Summer3 { get; set; }

    public decimal Summer4 { get; set; }

    public decimal Summer5 { get; set; }

    public decimal SummerOthers { get; set; }

    public decimal SummerTotalHoursEnrolled { get; set; }

    public DateTime? SummerActualStartDate { get; set; }

    public decimal AcademicPeriodTotalHours { get; set; }

    public decimal CumulativeHours { get; set; }

    public decimal? CumulativeGPA { get; set; }

    [MaxLength(4000)]
    public string? SatisfactoryAcademicProgress { get; set; }

    public DateTime? GradActualGraduationDate { get; set; }

    public DateTime? UndergradActualGraduationDate { get; set; }

    public DateTime? DateStudentWithdrew { get; set; }

    public DateTime? DateSchoolDeterminedStudentWithdrew { get; set; }

    public DateTime? DateStudentSuspended { get; set; }

    public DateTime? DateSchoolDeterminedStudentSuspended { get; set; }

    public DateTime? StudentLeaveDate { get; set; }

    public DateTime? DateSchoolDeterminedStudentLeave { get; set; }

    public decimal FallTuitionFee { get; set; }

    public decimal FallHealthFee { get; set; }

    public decimal SpringTuitionFee { get; set; }

    public decimal SpringHealthFee { get; set; }

    public decimal SummerTuitionFee { get; set; }

    public decimal SummerHealthFee { get; set; }

    public decimal AcademicPeriodTuitionTotalFee { get; set; }

    public decimal AcademicPeriodHealthTotalFee { get; set; }

    [MaxLength(4000)]
    public string? EMBACohort { get; set; }

    public bool? IsInMedSchool { get; set; }

    public decimal MedicineYearCredits { get; set; }

    public bool? IsCurrentWUEmployee { get; set; }

    public DateTime? ExpectedGraduationDate { get; set; }

    [MaxLength(4000)]
    public string? ApplicantType { get; set; }

    [MaxLength(4000)]
    public string? ClassStanding { get; set; }

    [MaxLength(4000)]
    public string? FirstAcademicPeriodfortheAcademicRecord { get; set; }

}