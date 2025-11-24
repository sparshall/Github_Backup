using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wdsectowdexam.Data
{
    [Table("ExamDaysAndTimes", Schema = "dbo")]
    public class ExamDaysAndTimes
    {
        [Key]
        [Column("edt_id")]
        public int ID { get; set; }
        [Column("edt_acad_period_id")]
        public string AcademicPeriodID { get; set; } = string.Empty;
        [Column("edt_exam_code")]
        public int Code { get; set; }
        [Column("edt_exam_beg")]
        public DateTime BeginDate { get; set; }
        [Column("edt_exam_end")]
        public DateTime EndDate { get; set; }
        [Column("edt_create_dt")]
        public DateTime CreatedDate { get; set; }
        [Column("edt_main_dt")]
        public DateTime MainDate { get; set; }
        [Column("edt_created_by")]
        public int CreatedBy { get; set; }
    }
}
