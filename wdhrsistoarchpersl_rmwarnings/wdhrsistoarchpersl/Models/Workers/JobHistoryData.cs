using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("JobHistoryData", Schema = Worker.SCHEMA)]
    public class JobHistoryData : BaseModel
    {
        public string ExternalEmploymentId { get; set; }

        public string JobTitle { get; set; }

        public string Company { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? StartDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? EndDate { get; set; }

        public string ResponsibilitiesAndAchievements { get; set; }

        public string Location { get; set; }

        public string JobReference { get; set; }

        public string Contact { get; set; }
    }
}