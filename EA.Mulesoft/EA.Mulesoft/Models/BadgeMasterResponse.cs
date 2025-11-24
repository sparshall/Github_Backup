using EA.Mulesoft.Models.Domain;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models
{
    public class BadgeMasterResponse
        : MulesoftResponse<BadgeMaster>
    {
        [JsonProperty("data")]
        public override IList<BadgeMaster> Data { get; set; } = new List<BadgeMaster>();
    }
}
