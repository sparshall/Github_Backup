using System.Collections.Generic;

namespace EA.Mulesoft.Models.Domain
{
    public class Contact : BaseModel
    {
        public IList<Address> Addresses { get; set; }

        public IList<Email> EmailAddresses { get; set; }

        public IList<PhoneNumber> PhoneNumbers { get; set; }

        public IList<SocialMedia> SocialMedia { get; set; }

        public IList<WebUrl> Websites { get; set; }
    }
}