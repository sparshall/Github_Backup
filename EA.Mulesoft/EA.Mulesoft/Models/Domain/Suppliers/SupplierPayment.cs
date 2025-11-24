using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Suppliers
{
    [Table("SupplierPayments", Schema = Supplier.SCHEMA)]
    public class SupplierPayment : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamsupplierpayment";

        [JsonProperty("Reference_id")]
        public string ReferenceId { get; set; }

        [JsonProperty("Supplier_id")]
        public string SupplierId { get; set; }

        public string ExternalPONumber { get; set; }

        public string InvoiceNumber { get; set; }

        public IList<PaymentsGroup> PaymentsGroupData { get; set; } = new List<PaymentsGroup>();

        public IList<SupplierInvoiceData> SupplierInvoiceData { get; set; } = new List<SupplierInvoiceData>();

        public string SuppliersInvoiceNumber { get; set; }

        public string StatutoryInvoiceType { get; set; }
    }
}
