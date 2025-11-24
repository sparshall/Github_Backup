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
    [Table("PeriodDetails", Schema = SCHEMA)]
    public class AcademicPeriodDetail : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamacadprddetail";

        [JsonProperty("AcademicPeriod_id")]
        public string AcademicPeriodId { get; set; }
        public string AcademicPeriod { get; set; }
        [JsonProperty("AcademicCalendar_id")]
        public string AcademicCalendarId { get; set; }
        public string AcademicCalendar { get; set; }
        [JsonProperty("PeriodType_id")]
        public string PeriodTypeId { get; set; }
        public string PeriodType { get; set; }
        [JsonProperty("AcademicYear_id")]
        public string AcademicYearId { get; set; }
        public string AcademicYear { get; set; }
        public string SortSemester { get; set; }
        public bool IsStandard { get; set; }
        [JsonProperty("StandardAcademicPeriod_id")]
        public string StandardAcademicPeriodId { get; set; }
        public string StandardAcademicPeriod { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? StandardStartDate { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? StandardEndDate { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? StartDate { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? EndDate { get; set; }
    }
}
