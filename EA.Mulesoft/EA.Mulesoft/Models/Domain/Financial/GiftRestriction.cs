using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("GiftRestrictions", Schema = BaseFinancial.SCHEMA)]
    public class GiftRestriction : BaseModel
    {
        public GiftPurpose PrimaryPurpose { get; set; }

        public IList<GiftPurpose> GiftPurposes { get; set; } = new List<GiftPurpose>();

        public string HonorariumType { get; set; }

        [JsonProperty("Release_Level_Reference")]
        public string ReleaseLevelReference { get; set; }

        public bool? MatchingRequirement { get; set; }

        public bool? AllowUnderwaterSpending { get; set; }

        public bool? YieldOnly { get; set; }

        public string DonorRestrictionExcerpt { get; set; }

        public string RestrictionDescription { get; set; }

        public string NatureOfRestriction { get; set; }

        public string RestrictedBy { get; set; }
    }
}
