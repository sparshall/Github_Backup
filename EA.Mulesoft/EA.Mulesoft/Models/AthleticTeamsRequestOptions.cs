using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models
{
    public class AthleticTeamsRequestOptions
        : BaseRequestOptions
    {
        /// <summary>
        /// Comma seperated list of Student Cohort ID's, specifically ID's correlating to athletic teams
        /// </summary>
        [JsonProperty("StudentCohort_id")]
        public string StudentCohortId { get; set; }
    }
}
