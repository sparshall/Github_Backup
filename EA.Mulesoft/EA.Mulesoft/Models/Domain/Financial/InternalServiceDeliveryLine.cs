using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("ISDOutboundLines", Schema = InternalServiceDeliveryOutbound.SCHEMA)]
    public class InternalServiceDeliveryLine : BaseModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int InternalServiceDeliveryLineNumber { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DateTimeOffset? DeliveryDate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public decimal? ExtendedAmount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public decimal? Quantity { get; set; }

        [JsonProperty("InternalServiceDeliveryLineID", NullValueHandling = NullValueHandling.Ignore)]
        public string InternalServiceDeliveryLineId { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public decimal? UnitCost { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [NotMapped]
        public IList<string> SpendCategory { get; set; }
        [Column("SpendCategory")]
        [JsonIgnore]
        public string SpendCategoryAsString
        {
            get { return string.Join(',', SpendCategory); }
            set { SpendCategory = value.Split(',').ToList(); }
        }

        [JsonProperty("Worktags", NullValueHandling = NullValueHandling.Ignore)]
        public IList<WorkTags> WorkTags { get; set; } = new List<WorkTags>();
    }
}
