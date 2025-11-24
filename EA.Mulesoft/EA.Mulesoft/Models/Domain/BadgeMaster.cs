using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain
{
    [Table("BadgeMaster", Schema = SCHEMA)]
    public class BadgeMaster : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eambadge";

        [JsonProperty("Badge_id")]
        public string BadgeId { get; set; }
        [JsonProperty("Universal_id")]
        public string UniversalId { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? LastChange { get; set; }
    }
}
