using EA.Mulesoft.Models.Domain.AthleticTeamMemberships;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain
{
    [Table("AthleticTeamMemberships", Schema = SCHEMA)]
    public class AthleticTeamMembership : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamathmember";

        [JsonProperty("AthleticTeamAssignment_id")]
        public string AthleticTeamAssignmentId { get; set; }
        public string AthleticTeamAssignment { get; set; }
        [JsonProperty("AcademicRecord_id")]
        public string AcademicRecordId { get; set; }
        public string AcademicRecord { get; set; }
        [JsonProperty("AthleticTeam_id")]
        public string AthleticTeamId { get; set; }
        public string AthleticTeam { get; set; }
        public List<AthleticMembershipData> AthleticMembershipData { get; set; }
    }
}
