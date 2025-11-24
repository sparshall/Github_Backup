using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("Nationality", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateNationality : Nationality
    {
    }
}
