using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace wdhrsistoarchpersl.Models
{
    [Table("HousingAssignments", Schema = SCHEMA)]
    public class HousingAssignments
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamstudenthousing";
        [Key]
        [JsonProperty("StudentHousing_id")]
        public string StudentHousingId { get; set; }
        public string StudentHousing { get; set; }
        public string Student { get; set; }
        [JsonProperty("Student_id")]
        public string StudentId { get; set; }
        [JsonProperty("AcademicPerson_id")]
        public string AcademicPersonId { get; set; }
        [JsonProperty("Universal_id")]
        public string UniversalId { get; set; }
        [JsonProperty("Location_id")]
        public string LocationId { get; set; }
        public string Location { get; set; }
        public string RoomNumber { get; set; }
        public string RoomType { get; set; }
        [JsonProperty("AssignmentStatus_id")]
        public string AssignmentStatusId { get; set; }
        public string AssignmentStatus { get; set; }
        [JsonProperty("AcademicPeriod_id")]
        public string AcademicPeriodId { get; set; }
        public string AcademicPeriod { get; set; }
        public string CheckInDate { get; set; }
        public string CheckOutDate { get; set; }
    }
}
