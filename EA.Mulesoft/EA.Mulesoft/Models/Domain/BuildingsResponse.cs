using System.Collections.Generic;
using EA.Mulesoft.Models.Domain.Locations;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class BuildingsResponse
        : MulesoftResponse<Building>
    {
        [JsonProperty("buildings")]
        public override IList<Building> Data { get; set; } = new List<Building>();
    }
}
