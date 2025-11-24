using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("GiftPurpose", Schema = BaseFinancial.SCHEMA)]
    public class GiftPurpose : BaseModel
    {
        public string Purpose { get; set; }

        [JsonProperty("Purpose_id")]
        public string PurposeId { get; set; }
    }
}
