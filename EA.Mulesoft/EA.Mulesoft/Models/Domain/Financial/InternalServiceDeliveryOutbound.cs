using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("ISDOutbound", Schema = SCHEMA)]
    public class InternalServiceDeliveryOutbound : BaseModel
    {
        public const string SCHEMA = "eamisdout";

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IList<InternalServiceDeliveryReference> InternalServiceDeliveryReference { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public InternalServiceDeliveryData InternalServiceDeliveryData { get; set; }
    }
}
