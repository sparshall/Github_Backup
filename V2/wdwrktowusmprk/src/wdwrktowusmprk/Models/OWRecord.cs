using EA.Email.Validation;
using EA.FileIO;
using EA.Mulesoft.Models.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace wdwrktowusmprk.Models
{
    public class OWRecord:Validated
    {
        public OWRecord()
        {
            AddValidationRule(() => string.IsNullOrWhiteSpace(RecordID), "Record id is required.");
           // AddValidationRule(() => string.IsNullOrWhiteSpace(EmployeeID), "Employee id is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(LegalLastName), "LastName  is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(LegalFirstName), "FirstName is required.");
        }

        public const char PADDING_CHAR = ' ';

        [Display(Name = "RecordID")]
        [ColumnOrder(0)]
        [FixedWidth(23, ' ', PaddingDirection.PadRight)]
        public string RecordID { get; set; }  // IS SourceID
        [Display(Name = "EmployeeID")]
        [ColumnOrder(1)]
        [FixedWidth(70, ' ', PaddingDirection.PadRight)]
        public int EmployeeID { get; set; }
        [Display(Name = "DriversLicenseExpiredate")]
        [ColumnOrder(2)]
        [FixedWidth(81, ' ', PaddingDirection.PadRight)]
        public DateTimeOffset? DriversLicenseExpiredate { get; set; }
        [Display(Name = "LegalLastName")]
        [ColumnOrder(3)]
        [FixedWidth(131, ' ', PaddingDirection.PadRight)]
        public string LegalLastName { get; set; }
        [Display(Name = "LegalFirstName")]
        [ColumnOrder(4)]
        [FixedWidth(181, ' ', PaddingDirection.PadRight)]
        public string LegalFirstName { get; set; }
        [Display(Name = "MiddleName")]
        [ColumnOrder(5)]
        [FixedWidth(231, ' ', PaddingDirection.PadRight)]
        public string MiddleName { get; set; }
        [Display(Name = "SuffixName")]
        [ColumnOrder(6)]
        [FixedWidth(251, ' ', PaddingDirection.PadRight)]
        public string SuffixName { get; set; }
        [Display(Name = "DOB")]
        [ColumnOrder(7)]
        [FixedWidth(271, ' ', PaddingDirection.PadRight)]
        public string DOB { get; set; }
        [Display(Name = "PersonType")]
        [ColumnOrder(8)]
        [FixedWidth(273, ' ', PaddingDirection.PadRight)]
        public string PersonType { get; set; }
        [Display(Name = "EmailAddress1")]
        [ColumnOrder(9)]
        [FixedWidth(423, ' ', PaddingDirection.PadRight)]
        public string EmailAddress1 { get; set; }
        [Display(Name = "BusinessPhone")]
        [ColumnOrder(10)]
        [FixedWidth(441, ' ', PaddingDirection.PadRight)]
        public string BusinessPhone { get; set; }
        [Display(Name = "MobilePhone")]
        [ColumnOrder(11)]
        public string MobilePhone { get; set; }
        [PropertyIgnore]
        public string Message { get; set; }
        [PropertyIgnore]
        public string Status { get; set; }
        [PropertyIgnore]
        [NotMapped]
        public new IList<ValidationError> Errors
        {
            get { return base.Errors; }
        }
        [PropertyIgnore]
        public override string ObjectIdentifier => $"RecordID: {RecordID}, EmployeeID: {EmployeeID}";

    }
}