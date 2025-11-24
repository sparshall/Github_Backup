using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("BasePayData", Schema = Worker.SCHEMA)]
    public class BasePayData : BaseModel
    {
        [Column(TypeName = "decimal(10,2)")]
        public decimal? Amount { get; set; }

        public string CompensationElement { get; set; }

        public string CompensationPlan { get; set; }

        public string CurrencyType { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? EffectiveDate { get; set; }

        public string Frequency { get; set; }

        public string SalaryID { get; set; }
    }
}