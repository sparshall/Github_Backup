using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("Name", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateName : Name
    {
    }
}
