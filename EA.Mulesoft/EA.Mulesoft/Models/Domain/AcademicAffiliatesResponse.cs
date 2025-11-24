using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class AcademicAffiliatesResponse
        : MulesoftResponse<AcademicAffiliate>
    {
        [JsonProperty("academicAffiliates")]
        public override IList<AcademicAffiliate> Data { get; set; } = new List<AcademicAffiliate>();
    }
}
