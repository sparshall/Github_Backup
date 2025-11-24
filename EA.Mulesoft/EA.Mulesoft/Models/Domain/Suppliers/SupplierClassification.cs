using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Suppliers
{
    [Table("SupplierClassification", Schema = Supplier.SCHEMA)]
    public sealed class SupplierClassification : BaseModel
    {
        [Column("SupplierClassification_id")]
        [JsonProperty("SupplierClassification_id", NullValueHandling = NullValueHandling.Include)]
        public string ClassificationId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Include)]
        public string Value { get; set; }
    }
}
