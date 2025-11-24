using System.Collections.Generic;
using EA.Mulesoft.Models.Domain.Financial;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public sealed class GiftsResponse
        : MulesoftResponse<Gift>
    {
        [JsonProperty("gifts")]
        public override IList<Gift> Data { get; set; } = new List<Gift>();
    }
}
