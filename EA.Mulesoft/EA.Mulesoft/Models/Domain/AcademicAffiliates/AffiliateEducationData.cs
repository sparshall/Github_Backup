using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("EducationData", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateEducationData : EducationData
    {
    }
}
