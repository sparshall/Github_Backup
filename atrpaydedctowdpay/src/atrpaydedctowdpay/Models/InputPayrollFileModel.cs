//using EA.FileIO.Attributes;
using EA.FileIO;
using System.ComponentModel;

namespace atrpaydedctowdpay.Models
{
    public class InputPayrollFileModel
    {   // Source,Campus_ID,Pay_Group,Deduction_Code,Ongoing,Start_Date,End_Date,Frequency,Total

        /// <summary>
        /// source: "ATRIUM"
        /// </summary>
        [ColumnOrder(1)]
        [DisplayName("Source")]
        public string Source { get; set; }

        /// <summary>
        /// Wu People ID
        /// </summary>
        [ColumnOrder(2)]
        [DisplayName("Campus_ID")]
        public int Campus_ID { get; set; } 

        /// <summary>
        /// BW or MON
        /// </summary>
        [ColumnOrder(3)]
        [DisplayName("Pay_Group")]
        public string Pay_Group { get; set; }

        /// <summary>
        /// "MEALPL"
        /// </summary>
        [ColumnOrder(4)]
        [DisplayName("Deduction_Code")]
        public string Deduction_Code { get; set; }

        /// <summary>
        /// "FALSE"
        /// </summary>
        [ColumnOrder(5)]
        [DisplayName("Ongoing")]
        public string Ongoing { get; set; }

        /// <summary>
        /// current date
        /// </summary>
        [ColumnOrder(6)]
        [DisplayName("Start_Date")]
        public string Start_Date { get; set; } //Sample: 2023-01-08

        /// <summary>
        /// ignored
        /// </summary>
        [ColumnOrder(7)]
        [DisplayName("End_Date")]
        public string End_Date { get; set; } //Sample: 2023-01-08

        /// <summary>
        /// "Pay Period"
        /// </summary>
        [ColumnOrder(8)]
        [DisplayName("Frequency")]
        public string Frequency { get; set; } //Sample: "Pay Period"

        /// <summary>
        /// total amount
        /// </summary>
        [ColumnOrder(9)]
        [DisplayName("Total")]
        public string Total { get; set; } //Sample:25.00
    }
}
