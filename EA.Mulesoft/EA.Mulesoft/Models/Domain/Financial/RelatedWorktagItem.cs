using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("GiftRelatedWorktagItems", Schema = BaseFinancial.SCHEMA)]
    public class RelatedWorktagItem : BaseModel
    {
        public string Worktag { get; set; }

        [JsonProperty("Worktag_id")]
        public string WorktagId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string WorktagType { get; set; }
    }
}
