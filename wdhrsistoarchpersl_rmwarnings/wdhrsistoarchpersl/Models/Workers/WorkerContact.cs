using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Contact", Schema = Worker.SCHEMA)]
    public class WorkerContact : Contact
    {
        public new IList<WorkerAddress> Addresses { get; set; }

        public new IList<WorkerEmail> EmailAddresses { get; set; }

        public new IList<WorkerPhoneNumber> PhoneNumbers { get; set; }

        public new IList<WorkerSocialMedia> SocialMedia { get; set; }

        public new IList<WorkerWebUrl> Websites { get; set; }
    }
}
