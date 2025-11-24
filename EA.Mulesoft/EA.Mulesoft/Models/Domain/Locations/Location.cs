using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.Locations
{
    [Table("Locations", Schema = SCHEMA)]
    public class Location : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eammsloc";

        [JsonProperty("Location_id")]
        public string LocationId { get; set; }
        public string LocationName { get; set; }
        public string LocationStatus { get; set; }
        public List<LocationTypes> LocationTypes { get; set; }
        public string LocationCampusDescription { get; set; }
        public LocationContact Contact { get; set; }
    }
}
