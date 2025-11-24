using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wdhrsistoarchpersl.Models.StudentsV2
{
    [Table("Courses", Schema = StudentV2.SCHEMA)]
    public class Courses : BaseModel
    {
        [JsonProperty("SectionListing_id")]
        public string SectionListingId { get; set; }
        public string SectionListing { get; set; }
        public string RegisteredDate { get; set; }
        [JsonProperty("InstructionalFormat_id")]
        public string InstructionalFormatId { get; set; }
        public string InstructionalFormat { get; set; }
        [JsonProperty("RegistrationStatus_id")]
        public string RegistrationStatusId { get; set; }
        public string RegistrationStatus { get; set; }
        [JsonProperty("MeetingPattern_id")]
        public string MeetingPatternId { get; set; }
        public string MeetingPattern { get; set; }
    }
}
