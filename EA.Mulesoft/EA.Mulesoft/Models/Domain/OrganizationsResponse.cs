using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class OrganizationsResponse
        : MulesoftResponse<Organization>
    {
        [JsonProperty("organizations")]
        public override IList<Organization> Data { get; set; } = new List<Organization>();
    }
}
