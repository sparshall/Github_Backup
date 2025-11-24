using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class StudentsResponseV2
        : MulesoftResponse<StudentV2>
    {
        [JsonProperty("students")]
        public override IList<StudentV2> Data { get; set; } = new List<StudentV2>();
    }
}
