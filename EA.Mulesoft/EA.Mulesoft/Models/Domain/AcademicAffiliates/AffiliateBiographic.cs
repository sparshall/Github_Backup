using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("Biographic", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateBiographic : Biographic
    {
        public new IList<AffiliateDisabilities> Disabilities { get; set; }

        public new IList<AffiliateGender> Genders { get; set; }

        public new AffiliateLifeEvents LifeEvents { get; set; }
    }
}
