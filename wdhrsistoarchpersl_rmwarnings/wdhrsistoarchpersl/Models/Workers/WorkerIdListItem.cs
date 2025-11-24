using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Workers
{
    public sealed class WorkerIdListItem
    {
        [JsonProperty("Universal_id")]
        public string UniversalId { get; set; }

        [JsonProperty("Worker_id")]
        public string WorkerId { get; set; }

        public string WorkerType { get; set; }
    }
}
