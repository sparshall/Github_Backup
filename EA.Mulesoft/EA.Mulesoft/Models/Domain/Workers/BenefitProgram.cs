using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("BenefitProgram", Schema = Worker.SCHEMA)]
    public class BenefitProgram : BaseModel
    {
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset BeginDate { get; set; }

        public string BenefitProgramName { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset EndDate { get; set; }

        public IList<BenefitCoverageData> HealthCareCoverageData { get; set; } = new List<BenefitCoverageData>();

        public string PlanYear { get; set; }
    }
}
