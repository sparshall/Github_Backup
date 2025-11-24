using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class AcademicPeriodsResponse
        : MulesoftResponse<AcademicPeriod>
    {
        [JsonProperty("academicPeriods")]
        public override IList<AcademicPeriod> Data { get; set; } = new List<AcademicPeriod>();
    }
}
