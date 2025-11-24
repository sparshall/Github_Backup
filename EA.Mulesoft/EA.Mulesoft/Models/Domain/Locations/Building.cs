using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Locations
{
    [Table("Buildings", Schema = SCHEMA)]
    public class Building : BaseLocation
    {
        [Required]
        [JsonProperty("Building_id")]
        public string BuildingId { get; set; }

        public string BuildingStatus { get; set; }

        public string BuildingName { get; set; }

        public string BuildingShortName { get; set; }

        public string Site { get; set; }

        public string SpaceOffice { get; set; }

        public string FacilityZone { get; set; }

        [ForeignKey("BuildingForeignKey")]
        [JsonIgnore]
        public IList<BuildingFloor> Floors { get; set; } = new List<BuildingFloor>();

        public string Ownership { get; set; }

        public string OwnerOther { get; set; }

        public string AreaExteriorWall { get; set; }

        public string AreaExteriorGross { get; set; }

        public string AreaInteriorGross { get; set; }

        public string AreaOccupiable { get; set; }

        public string AreaNonOccupiable { get; set; }

        public string AreaRoom { get; set; }

        public BuildingContact Contact { get; set; }

        [JsonProperty("AcademicUnit_id")]
        public string AcademicUnitId { get; set;}

        public string PrimaryUsageType { get; set;}

        public string SecondaryUsageType { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? LastUpdated { get; set; }
    }
}
