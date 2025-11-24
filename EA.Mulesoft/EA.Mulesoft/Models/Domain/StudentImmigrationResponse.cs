
using Newtonsoft.Json;
using System.Collections.Generic;

namespace EA.Mulesoft.Models.Domain
{
    public class StudentImmigrationResponse
        : MulesoftResponse<StudentImmigration>
    {
        [JsonProperty("ImmigrationData")]
        public override IList<StudentImmigration> Data { get; set; } = new List<StudentImmigration>();
    }
}