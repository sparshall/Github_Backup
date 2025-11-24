using System.Collections.Generic;
using EA.Mulesoft.Models.Domain.Financial;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class IsdOutboundResponse
        : MulesoftResponse<InternalServiceDeliveryOutbound>
    {
        [JsonProperty("isds")]
        public override IList<InternalServiceDeliveryOutbound> Data { get; set; } = new List<InternalServiceDeliveryOutbound>();
    }
}
