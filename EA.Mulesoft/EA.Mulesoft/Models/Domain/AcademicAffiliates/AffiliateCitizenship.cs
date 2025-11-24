using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("Citizenship", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateCitizenship : Citizenship
    {
    }
}
