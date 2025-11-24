using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain
{
    public class AcademicPeriodDetailsResponse : MulesoftResponse<AcademicPeriodDetail>
    {
        [JsonProperty("PeriodDetails")]
        public override IList<AcademicPeriodDetail> Data { get; set; } = new List<AcademicPeriodDetail>();
    }
}
