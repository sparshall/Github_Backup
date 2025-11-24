using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("ISDOutboundWorktags", Schema = InternalServiceDeliveryOutbound.SCHEMA)]
    public class WorkTags : BaseModel
    {
        [JsonProperty("ID")]
        public IList<WorkTagId> WorktagId { get; set; } = new List<WorkTagId>();
    }
}
