using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("Gender", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateGender : Gender
    {
    }
}
