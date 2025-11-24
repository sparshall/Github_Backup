using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Financial
{
    public enum DistributionRuleType
    {
        Flat,
        Percent
    }

    [Table("GiftDistributionRules", Schema = BaseFinancial.SCHEMA)]
    public class DistributionRule : BaseModel
    {
        public DistributionRuleType DistributionRuleType { get; set; }

        public string RuleOrder { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? DistributionAmount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? DistributionPercent { get; set; }

        public IList<RelatedWorktagItem> Worktags { get; set; } = new List<RelatedWorktagItem>();
    }
}
