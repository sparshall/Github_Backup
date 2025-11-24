using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wusmbadgetobmhub.Models
{
    [Table("v_Washu_Badge_Data")]   
    public class WusmBadgeDataModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long Badge_Number { get; set; }
        public string? Employee_ID { get; set; }
        public string? Student_ID { get; set; }
        public string? Last_Name { get; set; } 
        public string?   First_Name { get; set; }         
        public int Issue_Code { get; set; }
        public int Enabled { get; set; }
        public DateTime Last_Changed {  get; set; }


    }
}
