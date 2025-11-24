using System;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class SupplierPaymentRequestOptions
    {
        [JsonProperty("Company_id")]
        public string CompanyId { get; set; }

        [JsonProperty("delta_from")]
        public DateTimeOffset? DeltaFrom { get; set; }

        [JsonProperty("delta_through")]
        public DateTimeOffset? DeltaTo { get; set; }

        [JsonProperty("InvoiceType_id")]
        public string InvoiceTypeId { get; set; }
    }
}
