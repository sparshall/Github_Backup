using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("ISDOutboundReference", Schema = InternalServiceDeliveryOutbound.SCHEMA)]
    public class InternalServiceDeliveryReference : BaseModel
    {
        [JsonProperty("InternalServiceDeliveryReference", NullValueHandling = NullValueHandling.Ignore)]
        public IList<InternalServiceDeliveryReferenceItem> ReferenceItems { get; set; } = new List<InternalServiceDeliveryReferenceItem>();
    }
}
