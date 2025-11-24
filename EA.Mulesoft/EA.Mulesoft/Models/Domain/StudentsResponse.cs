using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class StudentsResponse
        : MulesoftResponse<Student>
    {
        [JsonProperty("students")]
        public override IList<Student> Data { get; set; } = new List<Student>();
    }
}
