using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class AcademicCoursesResponse
        : MulesoftResponse<AcademicCourse>
    {
        [JsonProperty("courses")]
        public override IList<AcademicCourse> Data { get; set; } = new List<AcademicCourse>();
    }
}
