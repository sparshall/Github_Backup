using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AthleticTeamMemberships
{
    [Table("AthleticMembershipData", Schema = AthleticTeamMembership.SCHEMA)]
    public class AthleticMembershipData : BaseModel
    {
        public string EffectiveDate { get; set; }
        [JsonProperty("Status_id")]
        public string StatusId { get; set; }
        public string Status { get; set; }
        [JsonProperty("AssignmentType_id")]
        public string AssignmentTypeId { get; set; }
        public string AssignmentType { get; set; }
    }
}
