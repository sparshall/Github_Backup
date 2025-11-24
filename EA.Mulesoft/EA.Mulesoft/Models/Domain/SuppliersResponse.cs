using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class SuppliersResponse
        : MulesoftResponse<Supplier>
    {
        [JsonProperty("Suppliers")]
        public override IList<Supplier> Data { get; set; } = new List<Supplier>();
    }
}
