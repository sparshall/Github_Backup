using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("EthnicCategory", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateEthnicCategory : EthnicCategory
    {
    }
}
