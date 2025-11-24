using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("ExamHistory", Schema = Worker.SCHEMA)]
    public class ExamHistory : BaseModel
    {
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? ExamDate { get; set; }

        public int? ExamScore { get; set; }

        public bool? ExamActive { get; set; }
    }
}