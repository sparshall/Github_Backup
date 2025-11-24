using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    public class WorkTag : BaseModel
    {
        public string WorktagType { get; set; }

        [JsonProperty("Worktag_id")]
        public string WorktagId { get; set; }
    }
}
