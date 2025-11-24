using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using EA.Mulesoft.Models.Domain.AcademicAppointees;

namespace EA.Mulesoft.Models.Domain
{
    [Table("AcademicAppointees", Schema = SCHEMA)]
    public class AcademicAppointee : BaseModel
    {
        [NotMapped]
        public const string SCHEMA = "eamappointee";

        public IList<Appointment> Appointment { get; set; } = new List<Appointment>();

        public Identification IdentificationInformation { get; set; }

        public AcademicAppointeeName Name { get; set; }

        public AcademicAppointeePersonalInformation PersonalInformation { get; set; }

        public IList<AcademicAppointeeReference> AcademicAppointeeReference { get; set; } = new List<AcademicAppointeeReference>();
    }
}
