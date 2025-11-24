using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wdstufinholdtobmhub.Models
{
    [Table("Financial_Holds_For_Students")]
    public class FileInputModel
    {
       
        [Key] public string Student_ID { get; set; } = string.Empty;

        public string Universal_Id { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Academic_Record {  get; set; } = string.Empty;

        public string HoldReason { get; set; } = string.Empty;

        public string Hold_Created_Date { get; set; } = string.Empty;
        

    }
}
