using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("Education", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateEducation : Education
    {
        public new IList<AffiliateEducationData> EducationData { get; set; }
    }
}
