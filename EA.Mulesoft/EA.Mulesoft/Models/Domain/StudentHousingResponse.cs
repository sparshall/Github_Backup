using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain
{
    public class StudentHousingResponse
        :MulesoftResponse<HousingAssignments>
    {
        [JsonProperty("HousingAssignments")]
        public override IList<HousingAssignments> Data { get; set; } = new List<HousingAssignments>();
    }
}
