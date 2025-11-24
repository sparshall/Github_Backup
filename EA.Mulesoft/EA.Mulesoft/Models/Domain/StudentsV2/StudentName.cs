using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("Name", Schema = StudentV2.SCHEMA)]
    public class StudentNameV2 : BaseModel
    {
        public string Prefix { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Suffix { get; set; }
        public string PreferredPrefix { get; set; }
        public string PreferredFirstName { get; set; }
        public string PreferredLastName { get; set; }
        public string PreferredSuffix { get; set; }
        public LocalNameDetail LocalNameDetail { get; set; }
    }
}
