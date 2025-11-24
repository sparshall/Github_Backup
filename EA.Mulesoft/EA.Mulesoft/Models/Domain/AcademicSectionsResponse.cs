using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class AcademicSectionsResponse
        : MulesoftResponse<AcademicSection>
    {
        [JsonProperty("Sections")]
        public override IList<AcademicSection> Data { get; set; } = new List<AcademicSection>();
    }
}
