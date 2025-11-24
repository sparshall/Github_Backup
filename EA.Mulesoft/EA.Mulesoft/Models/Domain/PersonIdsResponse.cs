using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class PersonIdsResponse
        : MulesoftResponse<PersonId>
    {
        [JsonProperty("ids")]
        public override IList<PersonId> Data { get; set; } = new List<PersonId>();
    }
}
