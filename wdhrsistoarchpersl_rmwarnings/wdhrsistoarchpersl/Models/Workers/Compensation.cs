using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Compensation", Schema = Worker.SCHEMA)]
    public class Compensation : BaseModel
    {
        public IList<BasePayData> BasePayData { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? TotalBasePayAnnualizedAmount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? TotalBasePayForMultiJobAnnualizedAmount { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? EffectiveDate { get; set; }
    }
}