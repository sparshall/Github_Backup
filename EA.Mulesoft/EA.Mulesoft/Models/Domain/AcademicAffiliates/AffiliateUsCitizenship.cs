using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("UsCitizenship", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateUsCitizenship : UsCitizenship
    {
    }
}
