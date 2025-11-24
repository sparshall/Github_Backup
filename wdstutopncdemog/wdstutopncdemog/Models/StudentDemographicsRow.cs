using EA.FileIO.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace wdstutopncdemog.Models
{
    public class StudentDemographicsRow
    {
        [Key]
        [MaxLength(10)]
        [ColumnOrder(1)]
        public string AccountNumber { get; set; }

        [MaxLength(25)]
        [ColumnOrder(2)]
        public string? ExternalNumber { get; set; } 

        [MaxLength(64)]
        [ColumnOrder(3)]
        public string? UsernameInExternalDirectory { get; set; } 

        [MaxLength(10)]
        [ColumnOrder(4)]
        public string? Title { get; set; } 

        [MaxLength(35)]
        [ColumnOrder(5)]
        public string? LastName { get; set; } 

        [MaxLength(25)]
        [ColumnOrder(6)]
        public string? FirstName { get; set; } 

        [MaxLength(35)]
        [ColumnOrder(7)]
        public string? MiddleName { get; set; } 

        [MaxLength(10)]
        [ColumnOrder(8)]
        public string? Suffix { get; set; } 

        [MaxLength(40)]
        [ColumnOrder(9)]
        public string? PreferredFirstName { get; set; }

        [MaxLength(10)]
        [ColumnOrder(10)]
        public string? DOB { get; set; }

		[MaxLength(1)]
        [ColumnOrder(11)]
        public string? SexCode { get; set; }

        [MaxLength(6)]
        [ColumnOrder(12)]
        public string? EthnicityCode { get; set; }

        [MaxLength(6)]
        [ColumnOrder(13)]
        public string? RaceCode { get; set; } 

        [MaxLength(1)]
        [ColumnOrder(14)]
        public string? MaritalStatusCode { get; set; } 

        [MaxLength(80)]
        [ColumnOrder(15)]
        public string? Email1 { get; set; } 

        [MaxLength(20)]
        [ColumnOrder(16)]
        public string? MobilePhone { get; set; }

		[MaxLength(100)]
        [ColumnOrder(17)]
        public string? LocalAddr1 { get; set; } 

        [MaxLength(100)]
        [ColumnOrder(18)]
        public string? LocalAddr2 { get; set; } 

        [MaxLength(40)]
        [ColumnOrder(19)]
        public string? LocalCity { get; set; } 

        [MaxLength(35)]
        [ColumnOrder(20)]
        public string? LocalState { get; set; } 

        [MaxLength(35)]
        [ColumnOrder(21)]
        public string? LocalZip { get; set; } 

        [MaxLength(52)]
        [ColumnOrder(22)]
        public string? LocalCountry { get; set; } 

        [MaxLength(25)]
        [ColumnOrder(23)]
        public string? LocalPhone { get; set; }

        [MaxLength(100)]
        [ColumnOrder(24)]
        public string? PermAddr1 { get; set; } 

        [MaxLength(100)]
        [ColumnOrder(25)]
        public string? PermAddr2 { get; set; } 

        [MaxLength(40)]
        [ColumnOrder(26)]
        public string? PermCity { get; set; } 

        [MaxLength(35)]
        [ColumnOrder(27)]
        public string? PermState { get; set; } 

        [MaxLength(35)]
        [ColumnOrder(28)]
        public string? PermZip { get; set; } 

        [MaxLength(52)]
        [ColumnOrder(29)]
        public string? PermCountry { get; set; }

        [MaxLength(20)]
        [ColumnOrder(30)]
        public string? PermPhone { get; set; } 

        [MaxLength(60)]
        [ColumnOrder(31)]
        public string? EmerContactName { get; set; } 

        [MaxLength(30)]
        [ColumnOrder(32)]
        public string? EmerContactRelationship { get; set; } 

        [MaxLength(80)]
        [ColumnOrder(33)]
        public string? EmerAddress1 { get; set; }

        [MaxLength(80)]
        [ColumnOrder(34)]
        public string? EmerAddress2 { get; set; } 

        [MaxLength(40)]
        [ColumnOrder(35)]
        public string? EmerCity { get; set; } 

        [MaxLength(35)]
        [ColumnOrder(36)]
        public string? EmerState { get; set; } 

        [MaxLength(35)]
        [ColumnOrder(37)]
        public string? EmerZip { get; set; } 

        [MaxLength(52)]
        [ColumnOrder(38)]
        public string? EmerCountry { get; set; }

        [MaxLength(20)]
        [ColumnOrder(39)]
        public string? EmerPhone { get; set; }

        [MaxLength(20)]
        [ColumnOrder(40)]
        public string? EmerMobilePhone { get; set; }

        [MaxLength(80)]
        [ColumnOrder(41)]
        public string? EmerEmail { get; set; } 

        [MaxLength(1)]
        [ColumnOrder(42)]
        public string? StudentFlag { get; set; } 

        [MaxLength(1)]
        [ColumnOrder(43)]
        public string? EmployeeFlag { get; set; }


        [MaxLength(10)]
        [ColumnOrder(44)]
        public string? FirstAttendanceDate { get; set; } 

        [MaxLength(10)]
        [ColumnOrder(45)]
        public string? LastEnrollmentTermCode { get; set; }

        [MaxLength(20)]
        [ColumnOrder(46)]
        public string? AcademicStatusCode { get; set; }

        [MaxLength(30)]
        [ColumnOrder(47)]
        public string? AcademicLevel { get; set; } 

        [MaxLength(20)]
        [ColumnOrder(48)]
        public string? CreditHours { get; set; }

        [MaxLength(10)]
        [ColumnOrder(49)]
        public string? CampusCode { get; set; }

        [MaxLength(1)]
        [ColumnOrder(50)]
        public string? RemoteLearningOnly { get; set; }

        [MaxLength(10)]
        [ColumnOrder(51)]
        public string? SchoolCode { get; set; } 

        [MaxLength(40)]
        [ColumnOrder(52)]
        public string? Program { get; set; }

        [MaxLength(10)][ColumnOrder(53)]
        public string? Major1Code { get; set; } 

        [MaxLength(100)]
        [ColumnOrder(54)]
        public string? Major1Description { get; set; } 

        [MaxLength(10)]
        [ColumnOrder(55)]
        public string? Major2Code { get; set; } 

        [MaxLength(100)]
        [ColumnOrder(56)]
        public string? Major2Description { get; set;}

        [MaxLength(20)]
        [ColumnOrder(57)]
        public string? GraduationClassYear { get; set; } 

        [MaxLength(10)]
        [ColumnOrder(58)]
        public string? GraduationDate { get; set; }

        [MaxLength(1)]
        [ColumnOrder(59)]
        public string? OnCampusResidentFlag { get; set; }

        [MaxLength(1)]
        [ColumnOrder(60)]
        public string? InternationalFlag { get; set; }

        [MaxLength(52)]
        [ColumnOrder(61)]
        public string? CountryOfOrigin { get; set; } 

        [MaxLength(20)]
        [ColumnOrder(62)]
        public string? VisaType { get; set; }

        [MaxLength(1)]
        [ColumnOrder(63)]
        public string? IsAthlete { get; set; }

        [MaxLength(10)]
        [ColumnOrder(64)]
        public string? SportCode { get; set; } 

        [MaxLength(10)]
        [ColumnOrder(65)]
        public string? SportCode2 { get; set; } 

        [MaxLength(10)]
        [ColumnOrder(66)]
        public string? SportCode3 { get; set; } 

        [MaxLength(10)]
        [ColumnOrder(67)]
        public string? WithdrawalDate { get; set; }

        [MaxLength(10)]
        [ColumnOrder(68)]
        public string? EligibilityPlanCode { get; set; }

        [MaxLength(10)]
        [ColumnOrder(69)]
        public string? EligibilityTermCode { get; set; }

        [MaxLength(255)]
        [ColumnOrder(70)]
        public string? StudentStatus { get; set; } 

        [MaxLength(255)]
        [ColumnOrder(71)]
        public string? PrimaryProgramOfStudyStatus { get; set; } 

        [MaxLength(255)]
        [ColumnOrder(72)]
        public string? PrimaryLanguage { get; set; }


        [MaxLength(1)]
        [ColumnOrder(73)]
        public string? EthnicityHispanic { get; set; } 

        [MaxLength(1)]
        [ColumnOrder(74)]
        public string? EthnicityNativeAmerican { get; set; }

        [MaxLength(1)]
        [ColumnOrder(75)]
        public string? EthnicityAsian { get; set; }  

        [MaxLength(1)]
        [ColumnOrder(76)]
        public string? EthnicityBlack { get; set; } 

        [MaxLength(1)]
        [ColumnOrder(77)]
        public string? EthnicityPacificIslander { get; set; }

        [MaxLength(1)]
        [ColumnOrder(78)]
        public string? EthnicityWhite { get; set; }

        [MaxLength(1)]
        [ColumnOrder(79)]
        public string?  EthnicityNonResident { get; set; } 

        [MaxLength(1)]
        [ColumnOrder(80)]
        public string? EthnicityNotReported { get; set; } 

        [MaxLength(80)]
        [ColumnOrder(81)]
        public string? EmerContact2Name { get; set; }

        [MaxLength(80)]
        [ColumnOrder(82)]
        public string? EmerContact2Relationship { get; set; }

        [MaxLength(80)]
        [ColumnOrder(83)]
        public string? Emer2Address1 { get; set; } 

        [MaxLength(80)]
        [ColumnOrder(84)]
        public string? Emer2Address2 { get; set; } 

        [MaxLength(80)]
        [ColumnOrder(85)]
        public string? Emer2Address3 { get; set; }

        [MaxLength(80)]
        [ColumnOrder(86)]
        public string? Emer2Address4 { get; set; } 


        [MaxLength(80)]
        [ColumnOrder(87)]
        public string? Emer2City { get; set; }

        [MaxLength(80)]
        [ColumnOrder(88)]
        public string? Emer2State { get; set; } 

        [MaxLength(80)]
        [ColumnOrder(89)]
        public string? Emer2Country { get; set; }

        [MaxLength(80)]
        [ColumnOrder(90)]
        public string? Emer2Zip { get; set; }

        [MaxLength(80)]
        [ColumnOrder(91)]
        public string? Emer2Phone { get; set; }

        [MaxLength(80)]
        [ColumnOrder(92)]
        public string? Emer2Email { get; set; }

        [MaxLength(80)]
        [ColumnOrder(93)]
        public string? Emer2MobilePhone { get; set; }

        [MaxLength(35)]
        [ColumnOrder(94)]
        public string? GenderIdentity { get; set; }

        [MaxLength(28)]
        [ColumnOrder(95)]
        public string? PreferredPronouns { get; set; } 


        [MaxLength(40)]
        [ColumnOrder(96)]
        public string? SexualOrientation { get; set; } 

        [MaxLength(40)]
        [ColumnOrder(97)]
        public string? Residence { get; set; }

        [MaxLength(40)]
        [ColumnOrder(98)]
        public string? AcademicSpecialCategory { get; set; }

    }
}