using System.Collections.Generic;
using EA.Mulesoft.Models.Domain.Suppliers;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class SupplierPaymentsResponse
        : MulesoftResponse<SupplierPayment>
    {
        [JsonProperty("payments")]
        public override IList<SupplierPayment> Data { get; set; } = new List<SupplierPayment>();
    }
}
