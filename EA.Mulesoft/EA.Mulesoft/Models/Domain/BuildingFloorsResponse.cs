using System.Collections.Generic;
using EA.Mulesoft.Models.Domain.Locations;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class BuildingFloorsResponse
        : MulesoftResponse<BuildingFloor>
    {
        [JsonProperty("floors")]
        public override IList<BuildingFloor> Data { get; set; } = new List<BuildingFloor>();
    }
}
