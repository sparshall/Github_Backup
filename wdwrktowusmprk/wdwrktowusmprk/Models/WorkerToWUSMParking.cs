using EA.Email.Validation;
using EA.FileIO;
using EA.FileIO.Attributes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wdwrktowusmprk.Models
{
    public class WorkerToWUSMParking : Validated
    {
        public WorkerToWUSMParking()
        {
            //OWRecord
            AddValidationRule(() => string.IsNullOrWhiteSpace(OWRecord), "Record id is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(EmployeeID.ToString()), "Employee id is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(LegalLastName), "LastName  is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(LegalFirstName), "FirstName is required.");

            //AARecord
            AddValidationRule(() => string.IsNullOrWhiteSpace(AARecord), "Record id is required.");
            //Remove not null FingerPrintCode per EA-9356
            //AddValidationRule(() => string.IsNullOrWhiteSpace(FingerPrintCode), "FingerPrintCode is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(MiscIDType.ToString()), "MiscID  is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(Employer), "Employer is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(Occupation), "Occupation  is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(SID), "SID is required.");

            //OSRecord
            AddValidationRule(() => string.IsNullOrWhiteSpace(OSRecord), "Record id is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(Code), "Code is required.");
        }

        public const char PADDING_CHAR = ' ';

        [PropertyIgnore]
        public int Id { get; set; }
        [Display(Name = "OWRecord")]
        [ColumnOrder(1)]
        [FixedWidth(0, PADDING_CHAR, PaddingDirection.PadRight)]
        public string OWRecord { get; set; }
        [Display(Name = "SSN")]
        [ColumnOrder(2)]
        [FixedWidth(20, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? SSN { get; set; }
        [Display(Name = "EmployeeID")]
        [ColumnOrder(3)]
        [FixedWidth(20, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? EmployeeID { get; set; }
        [Display(Name = "DL")]
        [ColumnOrder(4)]
        [FixedWidth(20, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? DL { get; set; }
        [Display(Name = "DLState")]
        [ColumnOrder(5)]
        [FixedWidth(2, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? DLState { get; set; }
        [Display(Name = "DLType")]
        [ColumnOrder(6)]
        [FixedWidth(5, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? DLType { get; set; }
        [Display(Name = "DriversLicenseExpiredate")]
        [ColumnOrder(7)]
        [FixedWidth(11, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? DriversLicenseExpiredate { get; set; }
        [Display(Name = "LegalLastName")]
        [ColumnOrder(8)]
        [FixedWidth(50, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? LegalLastName { get; set; }
        [Display(Name = "LegalFirstName")]
        [ColumnOrder(9)]
        [FixedWidth(50, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? LegalFirstName { get; set; }
        [Display(Name = "MiddleName")]
        [ColumnOrder(10)]
        [FixedWidth(50, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? MiddleName { get; set; }
        [Display(Name = "SuffixName")]
        [ColumnOrder(11)]
        [FixedWidth(20, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? SuffixName { get; set; }
        [Display(Name = "DOB")]
        [ColumnOrder(12)]
        [FixedWidth(10, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? DOB { get; set; }
        [Display(Name = "AgencyCode")]
        [ColumnOrder(13)]
        [FixedWidth(10, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? AgencyCode { get; set; }
        [Display(Name = "PersonType")]
        [ColumnOrder(14)]
        [FixedWidth(2, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? PersonType { get; set; }
        [Display(Name = "EmailAddress1")]
        [ColumnOrder(15)]
        [FixedWidth(50, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? EmailAddress1 { get; set; }
        [Display(Name = "EmailAddress2")]
        [ColumnOrder(16)]
        [FixedWidth(50, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? EmailAddress2 { get; set; }
        [Display(Name = "EmailAddress3")]
        [ColumnOrder(17)]
        [FixedWidth(50, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? EmailAddress3 { get; set; }
        [Display(Name = "BusinessPhone")]
        [ColumnOrder(18)]
        [FixedWidth(13, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? BusinessPhone { get; set; }
        [Display(Name = "BusinessExt")]
        [ColumnOrder(19)]
        [FixedWidth(5, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? BusinessExt { get; set; }
        [Display(Name = "MobilePhone")]
        [ColumnOrder(20)]
        [FixedWidth(13, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? MobilePhone { get; set; }
        [Display(Name = "MobileExt")]
        [ColumnOrder(21)]
        [FixedWidth(5, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? MobileExt { get; set; }
        [Display(Name = "Pager")]
        [ColumnOrder(22)]
        public string? Pager { get; set; }
        [Display(Name = "Newline1")]
        [ColumnOrder(23)]
        public string? Newline1 { get; set; }
        [Display(Name = "OARecord")]
        [ColumnOrder(24)]
        [FixedWidth(2, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? OARecord { get; set; }
        [Display(Name = "UserDefined1")]
        [ColumnOrder(25)]
        [FixedWidth(50, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? UserDefined1 { get; set; }
        [Display(Name = "UserDefined2")]
        [ColumnOrder(26)]
        [FixedWidth(50, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? UserDefined2 { get; set; }
        [Display(Name = "UserDefined3")]
        [ColumnOrder(27)]
        [FixedWidth(50, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? UserDefined3 { get; set; }
        [Display(Name = "UserDefined4")]
        [ColumnOrder(28)]
        [FixedWidth(50, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? UserDefined4 { get; set; }
        [Display(Name = "UserDefined5")]
        [ColumnOrder(29)]
        public string? UserDefined5 { get; set; }
        [Display(Name = "NewLine2")]
        [ColumnOrder(30)]
        public string? NewLine2 { get; set; }
        [Display(Name = "ADRecord")]
        [ColumnOrder(31)]
        [FixedWidth(2, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? ADRecord { get; set; }
        [Display(Name = "Block")]
        [ColumnOrder(32)]
        [FixedWidth(6, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? Block { get; set; }
        [Display(Name = "Street")]
        [ColumnOrder(33)]
        [FixedWidth(50, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? Street { get; set; }
        [Display(Name = "Suffix")]
        [ColumnOrder(34)]
        [FixedWidth(4, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? Suffix { get; set; }
        [Display(Name = "Direction")]
        [ColumnOrder(35)]
        [FixedWidth(4, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? Direction { get; set; }
        [Display(Name = "Apt")]
        [ColumnOrder(36)]
        [FixedWidth(6, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? Apt { get; set; }
        [Display(Name = "City")]
        [ColumnOrder(37)]
        [FixedWidth(20, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? City { get; set; }
        [Display(Name = "State")]
        [ColumnOrder(38)]
        [FixedWidth(2, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? State { get; set; }
        [Display(Name = "Zip")]
        [ColumnOrder(39)]
        [FixedWidth(10, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? Zip { get; set; }
        [Display(Name = "Country")]
        [ColumnOrder(40)]
        [FixedWidth(20, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? Country { get; set; }
        [Display(Name = "HomePhone")]
        [ColumnOrder(41)]
        [FixedWidth(13, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? HomePhone { get; set; }
        [Display(Name = "AddressType")]
        [ColumnOrder(42)]
        [FixedWidth(10, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? AddressType { get; set; }
        [Display(Name = "BillingFlag")]
        [ColumnOrder(43)]
        [FixedWidth(1, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? BillingFlag { get; set; }
        [Display(Name = "AddressLine2")]
        [ColumnOrder(44)]
        public string? AddressLine2 { get; set; }
        [Display(Name = "NewLine3")]
        [ColumnOrder(45)]
        public string? NewLine3 { get; set; }
        [Display(Name = "AARecord")]
        [ColumnOrder(46)]
        [FixedWidth(2, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? AARecord { get; set; }
        [Display(Name = "CID")]
        [ColumnOrder(47)]
        [FixedWidth(20, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? CID { get; set; }
        [Display(Name = "FBI")]
        [ColumnOrder(48)]
        [FixedWidth(20, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? FBI { get; set; }
        [Display(Name = "FingerPrintCode")]
        [ColumnOrder(49)]
        [FixedWidth(20, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? FingerPrintCode { get; set; }
        [Display(Name = "MiscID")]
        [ColumnOrder(50)]
        [FixedWidth(20, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? MiscID { get; set; }
        [Display(Name = "MiscIDState")]
        [ColumnOrder(51)]
        [FixedWidth(2, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? MiscState { get; set; }
        [Display(Name = "MiscIDType")]
        [ColumnOrder(52)]
        [FixedWidth(5, PADDING_CHAR, PaddingDirection.PadRight)]
        public decimal? MiscIDType { get; set; }
        [Display(Name = "MiscIDExpire")]
        [ColumnOrder(53)]
        [FixedWidth(10, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? MiscIDExpire { get; set; }
        [Display(Name = "PlaceofBirthCity")]
        [ColumnOrder(54)]
        [FixedWidth(20, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? PlaceofBirthCity { get; set; }
        [Display(Name = "PlaceofBirthState")]
        [ColumnOrder(55)]
        [FixedWidth(2, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? PlaceofBirthState { get; set; }
        [Display(Name = "PlaceofBirthCountry")]
        [ColumnOrder(56)]
        [FixedWidth(20, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? PlaceofBirthCountry { get; set; }
        [Display(Name = "Employer")]
        [ColumnOrder(57)]
        [FixedWidth(50, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? Employer { get; set; }
        [Display(Name = "Occupation")]
        [ColumnOrder(58)]
        [FixedWidth(50, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? Occupation { get; set; }
        [Display(Name = "SchoolName")]
        [ColumnOrder(59)]
        [FixedWidth(50, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? SchoolName { get; set; }
        [Display(Name = "TatooLocation")]
        [ColumnOrder(60)]
        [FixedWidth(20, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? TatooLocation { get; set; }
        [Display(Name = "TatooDescription")]
        [ColumnOrder(61)]
        [FixedWidth(60, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? TatooDescription { get; set; }
        [Display(Name = "SID")]
        [ColumnOrder(62)]
        public string? SID { get; set; }
        [Display(Name = "Newline4")]
        [ColumnOrder(63)]
        public string? Newline4 { get; set; }
        [Display(Name = "OSRecord")]
        [ColumnOrder(64)]
        [FixedWidth(2, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? OSRecord { get; set; }
        [Display(Name = "Code")]
        [ColumnOrder(65)]
        [FixedWidth(10, PADDING_CHAR, PaddingDirection.PadRight)]
        public string? Code { get; set; }
        [Display(Name = "Description")]
        [ColumnOrder(66)]
        public string? Description { get; set; }
        [Display(Name = "Message")]
        [ColumnOrder(67)]
        public string? Message { get; set; }
        [Display(Name = "Status")]
        [ColumnOrder(68)]
        public string? Status { get; set; }
        [PropertyIgnore]
        [NotMapped]
        public new IList<ValidationError> Errors
        {
            get { return base.Errors; }
        }
        [PropertyIgnore]
        public override string ObjectIdentifier => $"EmployeeID: {EmployeeID}";

    }
}
