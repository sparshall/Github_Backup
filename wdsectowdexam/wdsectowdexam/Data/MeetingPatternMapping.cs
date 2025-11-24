using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wdsectowdexam.Data
{
    [Table("MeetingPatternMapping", Schema = "dbo")]
    public class MeetingPatternMapping
    {
        [Key]
        [Column("mpm_id")]
        public int ID { get; set; }
        [Column("mpm_exam_code")]
        public int ExamCode { get; set; }
        [Column("mpm_days")]
        public string Days { get; set; } = string.Empty;
        [Column("mpm_exam_beg")]
        public string ExamBeginTime { get; set; } = string.Empty;
        [Column("mpm_exam_end")]
        public string ExamEndTime { get; set; } = string.Empty;
        [Column("mpm_active")]
        public char Active { get; set; }
        [Column("mpm_create_dt")]
        public DateTime CreatedDate { get; set; }
        [Column("mpm_main_dt")]
        public DateTime MainDate { get; set; }
        [Column("mpm_created_by")]
        public int CreatedBy { get; set; }
    }
}
