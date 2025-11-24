using EA.Mulesoft.Models.Domain.Locations;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain
{
    public class LocationsResponse : MulesoftResponse<Location>
    {
        [JsonProperty("locations")]
        public override IList<Location> Data { get; set; } = new List<Location>();
    }
}
