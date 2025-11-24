using System.Collections.Generic;
using EA.Mulesoft.Models.Domain.Financial;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class JournalResponse
        : MulesoftResponse<Journal>
    {
        [JsonProperty("journals")]
        public override IList<Journal> Data { get; set; } = new List<Journal>();
    }
}
