using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Suppliers
{
    [Table("SocialMedia", Schema = Supplier.SCHEMA)]
    public class SupplierSocialMedia : SocialMedia
    {
    }
}
