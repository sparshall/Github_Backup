using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("ISDOutboundWorktagID", Schema = InternalServiceDeliveryOutbound.SCHEMA)]
    public class WorkTagId : BaseModel
    {
        public string Name { get; set; }

        [JsonProperty("WType")]
        public string Type { get; set; }
    }
}
