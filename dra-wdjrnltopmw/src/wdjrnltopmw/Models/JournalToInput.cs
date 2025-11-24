using EA.FileIO;
using System.ComponentModel.DataAnnotations;


namespace wdjrnltopmw.Models
{
    public class JournalToInput 
    {

        [Display(Name = "JournalWID")]
        [ColumnOrder(1)]
        public string JournalWID { get; set; }
        [Display(Name = "JournalLineWID")]
        [ColumnOrder(2)]
        public string JournalLineWID { get; set; }
        [Display(Name = "JournalSource")]
        [ColumnOrder(3)]
        public string JournalSource { get; set; }
        [Display(Name = "Amount")]
        [ColumnOrder(4)]
        public string Amount { get; set; }
        [Display(Name = "DebitAmount")]
        [ColumnOrder(5)]
        public string DebitAmount { get; set; }
        [Display(Name = "CreditAmount")]
        [ColumnOrder(6)]
        public string CreditAmount { get; set; }
        [Display(Name = "AccountingDate")]
        [ColumnOrder(7)]
        public string AccountingDate { get; set; }
        [Display(Name = "Description")]
        [ColumnOrder(8)]
        public string Description { get; set; }
        [Display(Name = "JournalNumber")]
        [ColumnOrder(9)]
        public string JournalNumber { get; set; }
        [Display(Name = "OperationalTransaction")]
        [ColumnOrder(10)]
        public string OperationalTransaction { get; set; }
        [Display(Name = "ProjectNumber")]
        [ColumnOrder(11)]
        public string ProjectNumber { get; set; }
        [Display(Name = "CostCode")]
        [ColumnOrder(12)]
        public string CostCode { get; set; }
        [Display(Name = "RevenueCode")]
        [ColumnOrder(13)]
        public string RevenueCode { get; set; }
    }
}
