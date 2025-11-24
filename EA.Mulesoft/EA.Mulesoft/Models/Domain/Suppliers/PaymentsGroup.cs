using System;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Suppliers
{
    [Table("SupplierPaymentsGroup", Schema = Supplier.SCHEMA)]
    public class PaymentsGroup : BaseModel
    {
        public string SupplierInvoiceType { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public decimal? PaymentAmount { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DateTimeOffset? PaymentDate { get; set; }

        public string PaymentType { get; set; }

        public string TransactionReference { get; set; }
    }
}
