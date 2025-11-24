using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("Address", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateAddress : Address
    {
    }
}
