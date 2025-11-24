using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Suppliers
{
    [Table("SupplierPaymentsInvoiceData", Schema = Supplier.SCHEMA)]
    public class SupplierInvoiceData : BaseModel
    {
        public string SupplierInvoiceLine { get; set; }

        [JsonProperty("SupplierInvoiceLine_id")]
        public string SupplierInvoiceLineId { get; set; }
    }
}
