using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("MaritalStatus", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateMaritalStatus : MaritalStatus
    {
    }
}
