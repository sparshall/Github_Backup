using System.Collections.Generic;
using EA.Mulesoft.Models.Domain.Workers;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public sealed class WorkerIdsResponse
        : MulesoftResponse<WorkerIdListItem>
    {
        [JsonProperty("ids")]
        public override IList<WorkerIdListItem> Data { get; set; } = new List<WorkerIdListItem>();
    }
}
