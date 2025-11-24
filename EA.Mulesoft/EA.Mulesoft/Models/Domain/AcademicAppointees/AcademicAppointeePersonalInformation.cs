using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAppointees
{
    [Table("PersonalInformation", Schema = AcademicAppointee.SCHEMA)]
    public class AcademicAppointeePersonalInformation : BaseModel
    {
        public string CitizenshipCode { get; set; }

        public DateTimeOffset? DateOfBirth { get; set; }

        public string Ethnicity { get; set; }

        public string Gender { get; set; }

        public DateTimeOffset? MaritalStatusDate { get; set; }
    }
}
