using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain
{
    [Table("AthleticTeam", Schema = SCHEMA)]
    public class AthleticTeam : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamathletic";

        [JsonProperty("AthleticTeam_id")]
        public string AthleticTeamId { get; set; }
        public string AthleticTeamName { get; set; }
        [JsonProperty("AcademicUnit_id")]
        public string AcademicUnitId { get; set; }
        public string AcademicUnit { get; set; }
        public string Status { get; set; }
    }
}
