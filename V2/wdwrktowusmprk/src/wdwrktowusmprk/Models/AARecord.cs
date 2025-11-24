using EA.FileIO;
using EA.Email.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace wdwrktowusmprk.Models
{
    public  class AARecord: Validated
    {
        public AARecord()
        {
            AddValidationRule(() => string.IsNullOrWhiteSpace(RecordID), "Record id is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(FingerPrintCode), "FingerPrintCode is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(MiscIDType), "MiscID  is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(Employer), "Employer is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(Occupation), "Occupation  is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(SID), "SID is required.");
        }

        public const char PADDING_CHAR = ' ';

        [Display(Name = "RecordID")]
        [ColumnOrder(0)]
        [FixedWidth(43, ' ',PaddingDirection.PadRight)]
        public string RecordID { get; set; }
        [Display(Name = "FingerPrintCode")]
        [ColumnOrder(1)]
        [FixedWidth(85, ' ',PaddingDirection.PadRight)]
        public string FingerPrintCode { get; set; }
        [Display(Name = "MiscIDType")]
        [ColumnOrder(2)]
        [FixedWidth(142, ' ',PaddingDirection.PadRight)]
        public string MiscIDType { get; set; }
        [Display(Name = "Employer")]
        [ColumnOrder(3)]
        [FixedWidth(192, ' ',PaddingDirection.PadRight)]
        public string Employer { get; set; }
        [ColumnOrder(4)]
        [Display(Name = "Employer")]
        [FixedWidth(192, ' ', PaddingDirection.PadRight)]
        public string newline
        {
            get;
            set;
        }
        [Display(Name = "Occupation")]
        [ColumnOrder(5)]
        [FixedWidth(372, ' ', PaddingDirection.PadRight)]
        public string Occupation { get; set; }
        [Display(Name = "SID")]
        [ColumnOrder(6)]
        public string SID { get; set; }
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
        public override string ObjectIdentifier => $"RecordID: {RecordID}, FingerPrintCode: {FingerPrintCode}";
    }

    public class CombinedList
    {
        public List<OWRecord> OWRecordList { get; set; }
        public List<ADRecord> ADRecordList { get; set; }
        public List<OARecord> OARecordList { get; set; }
        public List<AARecord> AARecordList { get; set; }

    }
}
