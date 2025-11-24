using System.Collections.Generic;
using EA.Mulesoft.Models.Domain.Organizations;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class CostCenterWorktagsResponse
        : MulesoftResponse<CostCenter>
    {
        [JsonProperty("costCenters")]
        public override IList<CostCenter> Data { get; set; } = new List<CostCenter>();
    }
}
