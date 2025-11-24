using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("Ethnicity", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateEthnicity : Ethnicity
    {
    }
}
