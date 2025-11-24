using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.AcademicAffiliates
{
    [Table("Contact", Schema = AcademicAffiliate.SCHEMA)]
    public class AffiliateContact : Contact
    {
        public new IList<AffiliateAddress> Addresses { get; set; }

        public new IList<AffiliateEmail> EmailAddresses { get; set; }

        public new IList<AffiliatePhoneNumber> PhoneNumbers { get; set; }

        public new IList<AffiliateSocialMedia> SocialMedia { get; set; }

        public new IList<AffiliateWebUrl> Websites { get; set; }
    }
}
