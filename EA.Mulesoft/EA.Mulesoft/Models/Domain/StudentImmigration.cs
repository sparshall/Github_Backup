using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain
{
    [Table("StudentImmigration", Schema = SCHEMA)]
    public class StudentImmigration : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamstuimmg";

        public string StudentImmigration_id { get; set; }
        public string Student { get; set; }
        public string Student_id { get; set; }
        public string AcademicPerson_id { get; set; }
        public string Universal_id { get; set; }
        public string StudentImmigrationStatus { get; set; }
        public string StudentImmigrationStatus_id { get; set; }
        public string Institution { get; set; }
        public string Institution_id { get; set; }
        public string Country { get; set; }
        public string CountryCode { get; set; }
        public string CountryAbbreviation { get; set; }
        public string SEVIS_id { get; set; }
        public string SevisStatus { get; set; }
    }
}