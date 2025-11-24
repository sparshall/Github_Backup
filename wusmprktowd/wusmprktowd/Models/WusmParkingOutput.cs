using EA.Email.Attributes;
using EA.Email.Validation;
using EA.FileIO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
namespace wusmprktowd.Models
{
    public class WusmParkingOutput : Validated
    {
        public WusmParkingOutput()
        {
            AddValidationRule(() => string.IsNullOrWhiteSpace(Source), "Source required.");

            AddValidationRule(() => string.IsNullOrWhiteSpace(EmployeeID.ToString()), "Employee id must be numeric value required.");

            AddValidationRule(() => string.IsNullOrWhiteSpace(DeductionCode) ||
                                     !new string[] { "PARKPRE", "PARKPOST", "FINES" }.Contains(DeductionCode) ||
                                    (DeductionCode == "PARKPOST" && (!string.IsNullOrWhiteSpace(PayGroup) && PayGroup != "STP")), "DeductionCode is required or Not in the list or Paygroup is not valid using DeductionCode.");

            AddValidationRule(() => string.IsNullOrWhiteSpace(OnGoing), "OnGoing must be true or false.");

            AddValidationRule(() => string.IsNullOrWhiteSpace(StartDate), "StartDate is not in correct format required right format.");

            //AddValidationRule(() => string.IsNullOrWhiteSpace(EndDate), "EndDate is not in correct format required right format.");

            AddValidationRule(() => string.IsNullOrWhiteSpace(DeductionAmount), "DeductionAmount is required.");

        }

        [PropertyIgnore]
        public override string ObjectIdentifier => $"EmployeeID: {EmployeeID}, PayGroup: {PayGroup}";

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
        [PropertyIgnore]
        [NotMapped]
        public string? Message { get; set; }
        [PropertyIgnore]
        [NotMapped]
        public string? Status { get; set; }

        [PropertyIgnore]
        [NotMapped]
        public new IList<ValidationError> Errors
        {
            get { return base.Errors; }
        }
    }
}


