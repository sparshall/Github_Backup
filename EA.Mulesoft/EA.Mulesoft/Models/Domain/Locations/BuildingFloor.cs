using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Locations
{
    [Table("Floors", Schema = BaseLocation.SCHEMA)]
    public class BuildingFloor : BaseModel
    {
        [JsonProperty("Building_id")]
        public string BuildingId { get; set; }

        [JsonIgnore]
        public int? BuildingForeignKey { get; set; }

        [Required]
        [JsonProperty("Floor_id")]
        public string FloorId { get; set; }

        public string FloorName { get; set; }

        public string FloorStatus { get; set; }

        [ForeignKey("FloorForeignKey")]
        [JsonIgnore]
        public IList<BuildingRoom> Rooms { get; set; } = new List<BuildingRoom>();

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? LastUpdated { get; set; }
    }
}
