using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAppointees
{
    [Table("NationalIds", Schema = AcademicAppointee.SCHEMA)]
    public class NationalIdentification : BaseModel
    {
        public string NationalId { get; set; }

        public string NationalIdType { get; set; }

        public string NationalIdCountry { get; set; }

        public string NationalIdSharedReference { get; set; }

        public string NationalIdIssuedDate { get; set; }

        public string NationalIdExpirationDate { get; set; }

        public string NationalIdVerificationDate { get; set; }

        public string NationalIdIssuingAgency { get; set; }
    }
}
