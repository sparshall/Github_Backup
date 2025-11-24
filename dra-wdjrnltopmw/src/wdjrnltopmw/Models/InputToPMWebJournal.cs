using EA.Email.Validation;
using EA.FileIO;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wdjrnltopmw.Models
{
    public class InputToPMWebJournal : Validated
    {
        public InputToPMWebJournal()
        {
            AddValidationRule(() => string.IsNullOrWhiteSpace(JournalNumber)  && string.IsNullOrWhiteSpace(OperationalTransaction), "Required data element JournalNumber or OperartionalTransaction is required in order to add the journal into PMWeb.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(ProjectNumber), "Required data element ProjectNumber is required in order to add the journal into PMWeb.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(Description) && string.IsNullOrWhiteSpace(JournalSource), "Required data element Description or JournalSource is required in order to add the journal into PMWeb.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(AccountingDate), "Required data element AccountingDate is required in order to add the journal into PMWeb.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(Amount.ToString()), "Required data element Amount is required in order to add the journal into PMWeb.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(CostCode) && string.IsNullOrWhiteSpace(RevenueCode), "Required data element Spend (or Revenue) Category was not provided by Workday.");
        }

        [PropertyIgnore]
        [NotMapped]
        [Display(Name = "Id")]
        [ColumnOrder(1)]
        public int Id { get; set; }
        [Display(Name = "JournalNumber")]
        [ColumnOrder(2)]
        public string JournalNumber { get; set; }
        [Display(Name = "JournalLineWID")]
        [ColumnOrder(3)]
        public string JournalLineWID { get; set; }
        [Display(Name = "ProjectNumber")]
        [ColumnOrder(4)]
        public string ProjectNumber { get; set; }
        [Display(Name = "Description")]
        [ColumnOrder(5)]
        public string Description { get; set; }
        [Display(Name = "AccountingDate")]
        [ColumnOrder(6)]
        public string AccountingDate { get; set; }
        [Display(Name = "JournalSource")]
        [ColumnOrder(7)]
        public string JournalSource { get; set; }
        [Display(Name = "Amount")]
        [ColumnOrder(8)]
        public string Amount { get; set; }
        [Display(Name = "HardCoded1")]
        [ColumnOrder(9)]
        public string HardCoded1 { get; set; }
        [Display(Name = "HardCoded2")]
        [ColumnOrder(10)]
        public string HardCoded2 { get; set; }
        [Display(Name = "CalculatedUsingAccountingDate")]
        [ColumnOrder(11)]
        public string CalculatedUsingAccountingDate { get; set; }
        [Display(Name = "CostCode")]
        [ColumnOrder(12)]
        public string CostCode { get; set; }
        [Display(Name = "RevenueCode")]
        [ColumnOrder(13)]
        public string RevenueCode { get; set; }
        [Display(Name = "OperationalTransaction")]
        [ColumnOrder(14)]
        public string OperationalTransaction { get; set; }
        [PropertyIgnore]
        [NotMapped]
        public string Message { get; set; }
        [PropertyIgnore]
        [NotMapped]
        public string Status { get; set; }
        [PropertyIgnore]
        [NotMapped]
        public new IList<ValidationError> Errors
        {
            get { return base.Errors; }
        }

        [PropertyIgnore]
        public override string ObjectIdentifier => $"JournalNumber : {JournalNumber}, OperationalTransaction :{OperationalTransaction}, JournalLineWID : {JournalLineWID}";
    }
}
