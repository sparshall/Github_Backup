using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAppointees
{
    [Table("Visa", Schema = AcademicAppointee.SCHEMA)]
    public class Visa : BaseModel
    {
        public string VisaId { get; set; }

        public string VisaIdType { get; set; }

        public string VisaIdCountry { get; set; }

        public string VisaIdSharedReference { get; set; }

        public string VisaIdIssuedDate { get; set; }

        public string VisaIdExpirationDate { get; set; }

        public string VisaIdVerificationDate { get; set; }

        public string VisaIdVerifiedBy { get; set; }
    }
}
