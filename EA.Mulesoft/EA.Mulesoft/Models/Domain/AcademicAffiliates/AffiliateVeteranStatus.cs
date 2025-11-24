using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("VeteranStatus", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateVeteranStatus : VeteranStatus
    {
    }
}
