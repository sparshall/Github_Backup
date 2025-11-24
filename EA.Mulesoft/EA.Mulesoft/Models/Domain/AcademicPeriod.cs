using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using EA.Mulesoft.Models.Domain.AcademicPeriods;

namespace EA.Mulesoft.Models.Domain
{
    [Table("Periods", Schema = SCHEMA)]
    public class AcademicPeriod : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamacadperiod";

        [JsonProperty("AcademicPeriod_id")]
        public string AcademicPeriodId { get; set; }

        public string AcademicPeriodName { get; set; }

        [JsonProperty("AcademicPeriodType_id")]
        public string AcademicPeriodTypeId { get; set; }

        public string AcademicPeriodType { get; set; }

        [JsonProperty("AcademicCalendar_id")]
        public string AcademicCalendarId { get; set; }

        public string AcademicCalendar { get; set; }

        public string StandardStartDate { get; set; }

        public string StartDate { get; set; }

        public string EndDate { get; set; }

        public string StandardEndDate { get; set; }

        public bool DisplayDateRange { get; set; }

        public int WeeksOfInstruction { get; set; }

        public IList<AcademicPeriodUsage> AcademicPeriodUsages { get; set; }

        public string Status { get; set; }

        [JsonProperty("TimeZone_id")]
        public string TimeZoneId { get; set; }

        public string TimeZone { get; set; }

    }
}
