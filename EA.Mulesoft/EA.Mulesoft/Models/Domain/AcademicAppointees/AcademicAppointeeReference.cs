using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAppointees
{
    [Table("AcademicAppointeeReference", Schema = AcademicAppointee.SCHEMA)]
    public class AcademicAppointeeReference : BaseModel
    {
        public string IDType { get; set; }

        public string Value { get; set; }
    }
}
