using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain
{
    public class AcademicProgramsResponse
        : MulesoftResponse<AcademicProgram>
    {
        [JsonProperty("programs")]
        public override IList<AcademicProgram> Data { get; set; } = new List<AcademicProgram>();
    }
}
