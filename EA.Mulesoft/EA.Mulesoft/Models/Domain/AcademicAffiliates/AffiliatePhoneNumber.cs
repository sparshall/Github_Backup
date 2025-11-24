using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("PhoneNumber", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliatePhoneNumber : PhoneNumber
    {
    }
}
