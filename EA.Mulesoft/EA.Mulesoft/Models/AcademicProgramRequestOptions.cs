using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models
{
    public class AcademicProgramRequestOptions
        : BaseRequestOptions
    {
        /// <summary>
        /// Comma separated list of course section IDs from Workday.
        /// </summary>
        [JsonProperty("ProgramOfStudy_id")]
        public string ProgramOfStudyId { get; set; }
        /// <summary>
        /// A single Program of Study code from Workday
        /// </summary>
        [JsonProperty("ProgramOfStudyCode")]
        public string ProgramOfStudyCode { get; set; }
        /// <summary>
        /// Program of study effective date
        /// </summary>
        [JsonProperty("EffectiveDate")]
        public DateTimeOffset? EffectiveDate { get; set; }
    }
}
