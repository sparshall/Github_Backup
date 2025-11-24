using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Locations
{
    [Table("Rooms", Schema = BaseLocation.SCHEMA)]
    public class BuildingRoom : BaseModel
    {
        [JsonProperty("Location_id")]
        public string LocationId { get; set; }

        [JsonProperty("Assignee_id")]
        public string AssigneeId { get; set; }

        public string AssigneeName { get; set; }

        [JsonProperty("Building_id")]
        public string BuildingId { get; set; }

        [JsonProperty("Floor_id")]
        public string FloorId { get; set; }

        [JsonProperty("AcademicUnit_id")]
        public string AcademicUnitID { get; set; }

        [JsonIgnore]
        public int? FloorForeignKey { get; set; }

        [Required]
        [JsonProperty("Room_id")]
        public string RoomId { get; set; }

        [Column(TypeName = "decimal(10,4)")]
        public decimal Area { get; set; }

        public string Capacity { get; set; }

        public string DebtFinanced { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? FedInterestExpDate { get; set; }

        public string LabQualityCode { get; set; }

        public string LeaseCode { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? LoanFromDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? LoanToDate { get; set; }

        public string NotBillableSW { get; set; }

        public int OccupiableIndicator { get; set; }

        public string Ownership { get; set; }

        public string Prorate { get; set; }

        public string RoomCategory { get; set; }

        public string RoomCategoryDesc { get; set; }

        public string UsageType { get; set; }

        public string RoomDesc { get; set; }

        public string RoomName { get; set; }

        public string RoomStatus { get; set; }

        public string RoomType { get; set; }

        public string RoomTypeDesc { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? LastUpdated { get; set; }
    }
}
