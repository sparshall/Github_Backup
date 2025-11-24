using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("GovernmentId", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateGovernmentId : GovernmentId
    {
    }
}
