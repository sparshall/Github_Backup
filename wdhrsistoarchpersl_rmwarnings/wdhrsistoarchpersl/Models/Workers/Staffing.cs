using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Staffing", Schema = Worker.SCHEMA)]
    public class Staffing : BaseModel
    {
        [NotMapped]
        public IList<BusinessProcess> BusinessProcessTypes { get; set; } = new List<BusinessProcess>();

        [Column("BusinessProcessTypes", TypeName = "nvarchar(max)")]
        public string BusinessProcessTypesList
        {
            get { return string.Join(',', BusinessProcessTypes.Select(b => b.BusinessProcessType)); }
            set { BusinessProcessTypes = value.Split(',').Select(b => new BusinessProcess { BusinessProcessType = b }).ToList(); }
        }

        public string IsCorrectionOrCorrected { get; set; }

        public string IsRescindOrRescinded { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? TransactionEffectiveMoment { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? TransactionEntryMoment { get; set; }

        public string TransactionLogDescription { get; set; }
        public string WorkerId { get; set; }
        public Worker Worker { get; set; }
    }
}
