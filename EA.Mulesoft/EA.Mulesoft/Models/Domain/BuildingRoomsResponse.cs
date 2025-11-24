using System.Collections.Generic;
using EA.Mulesoft.Models.Domain.Locations;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class BuildingRoomsResponse
        : MulesoftResponse<BuildingRoom>
    {
        [JsonProperty("rooms")]
        public override IList<BuildingRoom> Data { get; set; } = new List<BuildingRoom>();
    }
}
