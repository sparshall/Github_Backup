using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class WorkersResponse
        : MulesoftResponse<Worker>
    {
        [JsonProperty("Workers")]
        public override IList<Worker> Data { get; set; } = new List<Worker>();
    }
}
