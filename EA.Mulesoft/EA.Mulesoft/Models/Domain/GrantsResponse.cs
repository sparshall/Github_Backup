using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using EA.Mulesoft.Models.Domain.FinancialGrants;

namespace EA.Mulesoft.Models.Domain
{
    public class GrantsResponse
        : MulesoftResponse<Grant>
    {
        [JsonProperty("grants")]
        public override IList<Grant> Data { get; set; } = new List<Grant>();
    }
}
