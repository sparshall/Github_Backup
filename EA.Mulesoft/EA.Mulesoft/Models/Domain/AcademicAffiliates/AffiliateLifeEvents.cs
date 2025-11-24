using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("LifeEvents", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateLifeEvents : LifeEvents
    {
    }
}
