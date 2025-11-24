using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicSections
{
    [Table("Component", Schema = AcademicSection.SCHEMA)]
    public class SectionComponent : BaseModel
    {
        [JsonProperty("MeetingPattern_id")]
        public string MeetingPatternId { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }

        [JsonProperty("MeetingDayPattern_id")]
        public string MeetingDayPatternId { get; set; }

        [JsonProperty("Location_id")]
        public string LocationId { get; set; }
        public bool LocationRequired { get; set; }
    }
}
