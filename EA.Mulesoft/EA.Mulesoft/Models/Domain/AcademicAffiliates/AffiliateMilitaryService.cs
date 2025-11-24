using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("MilitaryService", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateMilitaryService : MilitaryService
    {
    }
}
