using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain
{
    public class AcademicProgramDetailsResponse
        : MulesoftResponse<AcademicProgramDetail>
    {
        [JsonProperty("ProgramDetails")]
        public override IList<AcademicProgramDetail> Data { get; set; } = new List<AcademicProgramDetail>();
    }
}
