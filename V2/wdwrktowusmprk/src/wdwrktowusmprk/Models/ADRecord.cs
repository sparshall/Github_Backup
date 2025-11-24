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
    public class ADRecord:Validated
    {
        public const char PADDING_CHAR = ' ';

        [Display(Name = "RecordID")]
        [ColumnOrder(0)]
        [FixedWidth(9, ' ', PaddingDirection.PadRight)]
        public string RecordID { get; set; }  
        [Display(Name = "AddressLine1")]
        [ColumnOrder(1)]
        [FixedWidth(73, ' ', PaddingDirection.PadRight)]
        public string AddressLine1 { get; set; }
        [Display(Name = "City")]
        [ColumnOrder(2)]
        [FixedWidth(93, ' ', PaddingDirection.PadRight)]
        public string City { get; set; }
        [Display(Name = "State")]
        [ColumnOrder(3)]
        [FixedWidth(95, ' ', PaddingDirection.PadRight)]
        public string State { get; set; }
        [Display(Name = "Zip")]
        [ColumnOrder(4)]
        [FixedWidth(125, ' ', PaddingDirection.PadRight)]
        public string Zip { get; set; }
        [Display(Name = "HomePhone")]
        [ColumnOrder(5)]
        [FixedWidth(149, ' ', PaddingDirection.PadRight)]
        public string HomePhone { get; set; }
        [Display(Name = "AddressLine2")]
        [ColumnOrder(6)]
        public string AddressLine2 { get; set; }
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
        public override string ObjectIdentifier => $"RecordID: {RecordID}, AddressLine1: {AddressLine1}";
    }
}
