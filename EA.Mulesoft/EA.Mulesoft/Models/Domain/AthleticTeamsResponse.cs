using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain
{
    public class AthleticTeamsResponse
        : MulesoftResponse<AthleticTeam>
    {
        [JsonProperty("athleticTeams")]
        public override IList<AthleticTeam> Data { get; set; } = new List<AthleticTeam>();
    }
}
