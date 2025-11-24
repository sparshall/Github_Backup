using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("Genders", Schema = StudentV2.SCHEMA)]
    public class StudentGenderV2 : BaseModel
    {
        public string GenderType { get; set; }
        public string GenderCategory { get; set; }
        public string GenderIdentity { get; set; }
        public string Pronoun_id { get; set; }
        public string Pronoun { get; set; }
    }
}
