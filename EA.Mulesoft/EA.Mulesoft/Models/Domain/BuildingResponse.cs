using System.Collections.Generic;
using EA.Mulesoft.Models.Domain.Locations;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class BuildingResponse
    {
        [JsonProperty("building")]
        public Building Building { get; set; }

        [JsonProperty("errors", NullValueHandling = NullValueHandling.Ignore)]
        public IList<Error> Errors { get; set; }
    }
}
