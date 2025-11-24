using System;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("BenefitCoverageData", Schema = Worker.SCHEMA)]
    public class BenefitCoverageData : BaseModel
    {
        [JsonProperty("BenefitPlan_id")]
        public string BenefitPlanId { get; set; }

        [JsonProperty("BenefitPlanProvider_id")]
        public string BenefitPlanProviderId { get; set; }

        public string BenefitPlanProviderName { get; set; }

        public string BenefitPlanType { get; set; }

        public string CoverageTarget { get; set; }

        public bool ElectionIsCorrectedOrRescinded { get; set; }

        public string ElectionStatus { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset OriginalCoverageBeginDate { get; set; }
    }
}
