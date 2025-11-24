using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("Email", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateEmail : Email
    {
    }
}
