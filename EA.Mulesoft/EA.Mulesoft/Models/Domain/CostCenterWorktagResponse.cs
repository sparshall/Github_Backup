using EA.Mulesoft.Models.Domain.Organizations;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class CostCenterWorktagResponse
    {
        [JsonProperty("costCenter")]
        public CostCenter Data { get; set; }
    }
}
