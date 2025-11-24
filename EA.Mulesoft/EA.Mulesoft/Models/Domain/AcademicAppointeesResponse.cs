using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class AcademicAppointeesResponse
        : MulesoftResponse<AcademicAppointee>
    {
        [JsonProperty("appointees")]
        public override IList<AcademicAppointee> Data { get; set; } = new List<AcademicAppointee>();
    }
}
