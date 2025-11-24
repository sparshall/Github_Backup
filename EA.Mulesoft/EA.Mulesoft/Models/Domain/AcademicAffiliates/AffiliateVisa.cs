using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("Visa", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateVisa : Visa
    {
    }
}
