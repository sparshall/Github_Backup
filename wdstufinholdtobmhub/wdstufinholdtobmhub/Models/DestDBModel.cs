using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace wdstufinholdtobmhub.Models
{
  
    [Table("atrmt_student_financial_holds")]
    public class DestDBModel
    {
        public DestDBModel() { }

        public DestDBModel(FileInputModel fileInputModel) {
        Student_ID = fileInputModel.Student_ID;

            Universal_Id = fileInputModel.Universal_Id;

           FirstName = fileInputModel.FirstName;

            LastName = fileInputModel.LastName; 

            Academic_Record = fileInputModel.Academic_Record;

            HoldReason = fileInputModel.HoldReason;

            Hold_Created_Date = fileInputModel.Hold_Created_Date;

        }
        [Key] public int ID { get; set; } 
         public string Student_ID { get; set; } = string.Empty;

        public string Universal_Id { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Academic_Record { get; set; } = string.Empty;

        public string HoldReason { get; set; } = string.Empty;

        public string Hold_Created_Date { get; set; } = string.Empty;


    }
}
