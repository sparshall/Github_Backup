using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("Disabilities", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateDisabilities : Disabilities
    {
    }
}
