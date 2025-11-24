using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("Gifts", Schema = BaseFinancial.SCHEMA)]
    public class Gift : BaseModel
    {
        public const string SCHEMA = "eamgift";

        [JsonProperty("Gift_id")]
        public string GiftId { get; set; }

        public string Status { get; set; }

        public string GiftName { get; set; }

        public string GiftNameAlternate { get; set; }

        public DateTimeOffset? DateGiftEstablished { get; set; }

        public string GiftClassification { get; set; }

        [JsonProperty("GiftClassification_id")]
        public string GiftClassificationId { get; set; }

        public string InvestmentPool { get; set; }

        [JsonProperty("InvestmentPool_id")]
        public string InvestmentPoolId { get; set; }

        [JsonProperty("Company_id")]
        public string CompanyId { get; set; }

        public IList<GiftResponsibleOrg> GiftResponsibleOrg { get; set; } = new List<GiftResponsibleOrg>();

        public string GiftType { get; set; }

        [JsonProperty("GiftType_id")]
        public string GiftTypeId { get; set; }

        public IList<GiftPurpose> GiftPurpose { get; set; } = new List<GiftPurpose>();

        public string ApprovalLevel { get; set; }

        [JsonProperty("ApprovalLevel_id")]
        public string ApprovalLevelId { get; set; }

        public string Origination { get; set; }

        [JsonProperty("Origination_id")]
        public string OriginationId { get; set; }

        public bool? AdminFeeApplies { get; set; }

        public string Restriction { get; set; }

        public IList<GiftWorktag> Worktags { get; set; } = new List<GiftWorktag>();

        public IList<RelatedWorktagItem> PurchaseWorktags { get; set; } = new List<RelatedWorktagItem>();

        public IList<RelatedWorktagItem> ReinvestmentWorktags { get; set; } = new List<RelatedWorktagItem>();

        public bool? MandatoryReinvestment { get; set; }

        public bool? PayFlatAmountAndReinvestBalance { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? ReinvestmentAmount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? ReinvestmentPercent { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? UntilPrincipalAmount { get; set; }

        public DateTimeOffset? UntilReinvestmentDate { get; set; }

        public IList<DistributionRule> IncomeDistributionRules { get; set; } = new List<DistributionRule>();

        public GiftRestriction GiftRestriction { get; set; }
    }
}
