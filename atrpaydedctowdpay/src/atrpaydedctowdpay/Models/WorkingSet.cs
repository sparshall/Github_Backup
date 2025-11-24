using EA.Email.Attributes;
using EA.Email.Validation;
using IdentityServer4.Extensions;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace atrpaydedctowdpay.Models
{
    [Table("WorkingSet", Schema = "dbo")]
    public class WorkingSet : Validated
    {
        public enum Statuses { Extracted, Transformed, Loaded, Invalid, Failed };

        /// <summary>
        /// add validations for this model object
        /// </summary>
        private void AddValidations()
        {

            AddValidationRule(() => WuPeopleId < 1, "atmp_wupid is required to be greater than zero.");
            AddValidationRule(() => Source != "ATRIUM", "the field Source is must be ATRIUM");
            AddValidationRule(() => string.IsNullOrEmpty(Pay_Group), "the field Pay_Group is required");
            AddValidationRule(() => Pay_Group != "BW" && Pay_Group != "MON", "the field Pay_Group must be BW or MON");
            AddValidationRule(() => Deduction_Code != "MEALPL", "the field Deduction_Code must be MEALPL");
            AddValidationRule(() => Ongoing != "FALSE", "the field Ongoing must be FALSE");
            AddValidationRule(() => string.IsNullOrEmpty(Start_Date), "the field Start_Date is required");
            AddValidationRule(() => Frequency != "Pay Period", "the field Frequency must be 'Pay Period'");
            AddValidationRule(() => string.IsNullOrEmpty(Total), "the field Total is required");
        }

        /// <summary>
        /// default constructor for EF
        /// </summary>
        public WorkingSet() 
        {
            // add validations
            AddValidations();
        }

        /// <summary>
        /// construct from our delta
        /// </summary>
        /// <param name="sisPerson"></param>
        public WorkingSet(InputPayrollFileModel payrollFile)
        {

            Source = payrollFile.Source.Trim();
            WuPeopleId = payrollFile.Campus_ID;
            Pay_Group = payrollFile.Pay_Group.Trim();
            Deduction_Code = payrollFile.Deduction_Code.Trim();
            Ongoing = payrollFile.Ongoing.Trim();
            Start_Date = payrollFile.Start_Date.Trim();
            End_Date = payrollFile.End_Date.Trim();
            Frequency = payrollFile.Frequency.Trim();
            Total = payrollFile.Total.Trim();

            ValidationMessage = string.Empty;
            ValidationStatus = Statuses.Extracted.ToString();

            // add validations
            AddValidations();
        }

        public string ValidationMessage { get; set; }
        public string ValidationStatus { get; set; }

        /// <summary>
        /// Wu People ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int WuPeopleId { get; set; }

        /// <summary>
        /// source: "ATRIUM"
        /// </summary>
        public string Source { get; set; }

        /// <summary>
        /// BW or MON
        /// </summary>
        public string Pay_Group { get; set; }

        /// <summary>
        /// "MEALPL"
        /// </summary>
        public string Deduction_Code { get; set; }

        /// <summary>
        /// "FALSE"
        /// </summary>
        public string Ongoing { get; set; }

        /// <summary>
        /// current date
        /// </summary>
        public string Start_Date { get; set; } //Sample: 2023-01-08

        /// <summary>
        /// ignored
        /// </summary>
        public string End_Date { get; set; } //Sample: 2023-01-08

        /// <summary>
        /// "Pay Period"
        /// </summary>
        public string Frequency { get; set; } //Sample: "Pay Period"

        /// <summary>
        /// total amount
        /// </summary>
        public string Total { get; set; } //Sample:25.00

        /// <summary>
        /// Employee ID
        /// </summary>
        /// <remarks>
        /// transformed from SIS atrmt_people table by WuPeopleId
        /// </remarks>
        public string EmployeeId { get; set; } 


        /// <summary>
        /// for validation
        /// </summary>
        public override string ObjectIdentifier => $"WuPeopleId: {WuPeopleId} ";
    }

}
