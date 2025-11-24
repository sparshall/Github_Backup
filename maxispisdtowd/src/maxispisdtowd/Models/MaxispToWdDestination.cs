using System.ComponentModel.DataAnnotations;

namespace maxispisdtowd.Models
{
    public class MaxispToWdDestination
    {
        [Required]
        [Display(Name = "Record Type")]
        public string RecordType { get; set; }

        [Display(Name = "ISD ID")]
        public string IsdId { get; set; }

        [Required]
        [Display(Name = "Document Date")]
        public string DocumentDate { get; set; }

        [Display(Name = "Header Company")]
        public string HeaderCompany { get; set; }

        [Required]
        [Display(Name = "Internal Service Provider")]
        public string InternalServiceProvider { get; set; }

        [Display(Name = "Currency")]
        public string Currency { get; set; }


        [Display(Name = "Header Memo")]
        public string HeaderMemo { get; set; }

        [Display(Name = "Sales Item")]
        public string SalesItem { get; set; }

        [Display(Name = "Header Cost Center")]
        public string HeaderCostCenter { get; set; }

        [Display(Name = "Header Program")]
        public string HeaderProgram { get; set; }

        [Display(Name = "Header Gift")]
        public string HeaderGift { get; set; }

        [Display(Name = "Header Project")]
        public string HeaderProject { get; set; }

        [Display(Name = "Header Fund")]
        public string HeaderFund { get; set; }


        [Display(Name = "Header Function")]
        public string HeaderFunction { get; set; }


        [Display(Name = "Header Business Unit")]
        public string HeaderBusinessUnit { get; set; }


        [Display(Name = "Header Region")]
        public string HeaderRegion { get; set; }

        [Display(Name = "Header Assignee")]
        public string HeaderAssignee { get; set; }

        [Display(Name = "Line Company")]
        public string LineCompany { get; set; }


        [Required]
        [Display(Name = "Line Number")]
        public string LineNumber { get; set; }

        [Display(Name = "Item")]
        public string Item { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Line Memo")]
        public string LineMemo { get; set; }


        [Display(Name = "Revenue Category")]
        public string RevenueCategory { get; set; }

        [Required]
        [Display(Name = "Spend Category")]
        public string SpendCategory { get; set; }

        [Display(Name = "Quantity")]
        public string Quantity { get; set; }

        [Display(Name = "Unit of Measure")]
        public string UnitOfMeasure { get; set; }

        [Display(Name = "Unit Cost")]
        public string UnitCost { get; set; }

        [Required]
        [Display(Name = "Extended Amount")]
        public string ExtendedAmount { get; set; }

        [Display(Name = "Requester")]
        public string Requester { get; set; }

        [Display(Name = "Delivery Date")]
        public string DeliveryDate { get; set; }

        [Required]
        [Display(Name = "Cost Center")]
        public string CostCenter { get; set; }

        [Display(Name = "Program")]
        public string Program { get; set; }

        [Display(Name = "Gift")]
        public string Gift { get; set; }

        [Display(Name = "Grant")]
        public string Grant { get; set; }


        [Display(Name = "Project")]
        public string Project { get; set; }

        [Display(Name = "Non-Carryforward")]
        public string NonCarryforward { get; set; }

        [Display(Name = "Fund")]
        public string Fund { get; set; }

        [Display(Name = "Function")]
        public string Function { get; set; }

        [Display(Name = "Business Unit")]
        public string BusinessUnit { get; set; }

        [Display(Name = "Region")]
        public string Region { get; set; }


        [Display(Name = "Assignee")]
        public string Assignee { get; set; }

    }
}
