using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wdsectowdexam.Data
{
    [Table("BlockScheduledCourses", Schema = "dbo")]
    public class BlockScheduledCourse
    {
        [Key]
        [Column("bsc_id")]
        public int ID { get; set; }
        [Column("bsc_exam_code")]
        public int ExamCode { get; set; }
        [Column("bsc_subject")]
        public string Subject { get; set; } = string.Empty;
        [Column("bsc_crs_title")]
        public string Title { get; set; } = string.Empty;
        [Column("bsc_crs_no")]
        public string CRSNo { get; set; } = string.Empty;
        [Column("bsc_active")]
        public char Active { get; set; }
        [Column("bsc_create_dt")]
        public DateTime CreatedDate { get; set; }
        [Column("bsc_main_dt")]
        public DateTime MainDate { get; set; }
        [Column("bsc_created_by")]
        public int CreatedBy { get; set; }
    }
}
