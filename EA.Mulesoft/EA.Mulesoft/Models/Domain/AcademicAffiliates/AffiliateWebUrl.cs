using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("WebUrl", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateWebUrl : WebUrl
    {
    }
}
