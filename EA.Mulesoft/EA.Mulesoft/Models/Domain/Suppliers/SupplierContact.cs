using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Suppliers
{
    [Table("Contact", Schema = Supplier.SCHEMA)]
    public class SupplierContact : Contact
    {
        public new IList<SupplierAddress> Addresses { get; set; }

        public new IList<SupplierEmail> EmailAddresses { get; set; }

        public new IList<SupplierPhoneNumber> PhoneNumbers { get; set; }

        public new IList<SupplierSocialMedia> SocialMedia { get; set; }

        public new IList<SupplierWebUrl> Websites { get; set; }
    }
}
