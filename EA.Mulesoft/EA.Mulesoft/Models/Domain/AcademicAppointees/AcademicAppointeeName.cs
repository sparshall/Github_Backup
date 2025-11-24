using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAppointees
{
    [Table("Name", Schema = AcademicAppointee.SCHEMA)]
    public class AcademicAppointeeName : Name
    {
    }
}
