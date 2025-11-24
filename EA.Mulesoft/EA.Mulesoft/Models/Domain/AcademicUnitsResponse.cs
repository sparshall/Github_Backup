using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class AcademicUnitsResponse
        : MulesoftResponse<AcademicUnit>
    {
        [JsonProperty("organizations")]
        public override IList<AcademicUnit> Data { get; set; } = new List<AcademicUnit>();
    }
}
