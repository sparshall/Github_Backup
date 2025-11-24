using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("Emails", Schema = StudentV2.SCHEMA)]
    public class StudentEmailV2 : BaseModel
    {
        public string SourceSystemIDValue { get; set; }
        public string EmailAddress { get; set; }
        public string EmailComment { get; set; }
        public string EmailType { get; set; }
        public bool PrimaryIndicator { get; set; }
        public string Visibility { get; set; }
    }
}
