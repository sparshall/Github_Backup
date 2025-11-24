using EA.FileIO;
using EA.FileIO.Attributes;
using System.ComponentModel.DataAnnotations;

namespace wusmprktowd.Models
{
    public class WusmParkingInput
    {
        [Display(Name = "Source")]
        [ColumnOrder(1)]
        public string? Source { get; set; }
        [Display(Name = "EmployeeID")]
        [ColumnOrder(2)]
        public string? EmployeeID { get; set; }
        [Display(Name = "PayGroup")]
        [ColumnOrder(3)]
        public string? PayGroup { get; set; }
        [Display(Name = "DeductionCode")]
        [ColumnOrder(4)]
        public string? DeductionCode { get; set; }
        [Display(Name = "OnGoing")]
        [ColumnOrder(5)]
        public string? OnGoing { get; set; }
        [Display(Name = "StartDate")]
        [ColumnOrder(6)]
        public string? StartDate { get; set; }
        [Display(Name = "EndDate")]
        [ColumnOrder(7)]
        public string? EndDate { get; set; }
        [Display(Name = "Frequency")]
        [ColumnOrder(8)]
        public string? Frequency { get; set; }
        [Display(Name = "DeductionAmount")]
        [ColumnOrder(9)]
        public string? DeductionAmount { get; set; }
        [Display(Name = "GoalAmount")]
        [ColumnOrder(10)]
        public string? GoalAmount { get; set; }
    }
}
