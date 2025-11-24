using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain
{
    public class AthleticTeamMembershipsResponse
        : MulesoftResponse<AthleticTeamMembership>
    {
        [JsonProperty("AthleticTeamMemberships")]
        public override IList<AthleticTeamMembership> Data { get; set; } = new List<AthleticTeamMembership>();
    }
}
