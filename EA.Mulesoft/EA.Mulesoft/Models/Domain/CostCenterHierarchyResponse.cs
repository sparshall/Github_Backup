using System.Collections.Generic;
using EA.Mulesoft.Models.Domain.Organizations;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class CostCenterHierarchyResponse
        : MulesoftResponse<CostCenterHierarchy>
    {
        [JsonProperty("hierarchies")]
        public override IList<CostCenterHierarchy> Data { get; set; } = new List<CostCenterHierarchy>();
    }
}
