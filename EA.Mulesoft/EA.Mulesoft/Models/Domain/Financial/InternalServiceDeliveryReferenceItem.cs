using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("ISDOutboundReferenceItems", Schema = InternalServiceDeliveryOutbound.SCHEMA)]
    public class InternalServiceDeliveryReferenceItem : BaseModel
    {
        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }
    }
}
