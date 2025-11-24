using EA.Email.Validation;
using EA.FileIO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace wdwrktowusmprk.Models
{
    public class OARecord: Validated
    {
        public const char PADDING_CHAR = ' ';

        [Display(Name = "RecordID")]
        [ColumnOrder(0)]
        [FixedWidth(3, ' ', PaddingDirection.PadRight)]
        public string RecordID { get; set; }  
        [Display(Name = "UserDefined1")]
        [ColumnOrder(1)]
        [FixedWidth(53, ' ', PaddingDirection.PadRight)]
        public string UserDefined1 { get; set; }
        [Display(Name = "UserDefined2")]
        [ColumnOrder(2)]
        [FixedWidth(103, ' ', PaddingDirection.PadRight)]
        public string UserDefined2 { get; set; }
        [Display(Name = "UserDefined3")]
        [ColumnOrder(3)]
        [FixedWidth(153, ' ', PaddingDirection.PadRight)]
        public string UserDefined3 { get; set; }
        [Display(Name = "UserDefined4")]
        [ColumnOrder(4)]
        [FixedWidth(203, ' ', PaddingDirection.PadRight)]
        public string UserDefined4 { get; set; }
        [Display(Name = "UserDefined5")]
        [ColumnOrder(5)]
        public string UserDefined5 { get; set; }
        [PropertyIgnore]
        public string Message { get; set; }
        [PropertyIgnore]
        public string Status { get; set; }
        [PropertyIgnore]
        public override string ObjectIdentifier => $"RecordID: {RecordID}, UserDefined1: {UserDefined1}";
        [PropertyIgnore]
        [NotMapped]
        public new IList<ValidationError> Errors
        {
            get { return base.Errors; }
        }
    }
}
