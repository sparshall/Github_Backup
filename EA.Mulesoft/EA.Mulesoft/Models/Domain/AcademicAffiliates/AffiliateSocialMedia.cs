using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("SocialMedia", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateSocialMedia : SocialMedia
    {
    }
}
