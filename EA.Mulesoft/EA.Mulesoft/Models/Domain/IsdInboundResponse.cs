using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class IsdInboundResponse
    {
        [JsonProperty("isdsSubmit")]
        public IList<IsdInboundResponseItem> Data { get; set; } = new List<IsdInboundResponseItem>();
    }

    public class IsdInboundResponseItem
    {
        public string InternalServiceDeliveryDocumentNumber { get; set; }

        [JsonProperty("InternalServiceDelivery_id")]
        public string InternalServiceDeliveryId { get; set; }
    }
}
