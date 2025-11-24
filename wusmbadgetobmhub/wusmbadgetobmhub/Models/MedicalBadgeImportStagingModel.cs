using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wusmbadgetobmhub.Models
{
    [Table("bgt_medicalbadgeimportstaging")]
    public class MedicalBadgeImportStagingModel
    {
        public MedicalBadgeImportStagingModel() { }

        public MedicalBadgeImportStagingModel(IntDBModel source) {
            
            Badge_Number = source.Badge_Number;

            Employee_ID = source.Employee_ID;

            Student_ID = source.Student_ID;

            Last_Name = source.Last_Name;

            First_Name = source.First_Name;           

            Issue_Code = source.Issue_Code;

            Enabled = source.Enabled;

            Last_Changed = source.Last_Changed;        
        
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long Badge_Number { get; set; }
        public string? Employee_ID { get; set; }
        public string? Student_ID { get; set; }
        public string? Last_Name { get; set; }
        public string? First_Name { get; set; }        
        public int Issue_Code { get; set; }
        public int Enabled { get; set; }
        public DateTime Last_Changed { get; set; }
    }
}
