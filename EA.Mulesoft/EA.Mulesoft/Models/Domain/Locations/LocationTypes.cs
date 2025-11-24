using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.Locations
{
    [Table("LocationTypes", Schema = Location.SCHEMA)]
    public class LocationTypes :BaseModel
    {
        public string LocationType { get; set; }
        [JsonProperty("LocationType_id")]
        public string LocationTypeId { get; set; }
    }
}
