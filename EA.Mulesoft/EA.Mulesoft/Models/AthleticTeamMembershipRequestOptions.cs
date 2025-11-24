using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models
{
    public class AthleticTeamMembershipRequestOptions : BaseRequestOptions
    {
        /// <summary>
        /// Comma seperated list of athletic team assignment IDs
        /// </summary>
        [JsonProperty("AthleticTeamAssignment_id")]
        public string AthleticTeamAssignmentId { get; set; }
    }
}
