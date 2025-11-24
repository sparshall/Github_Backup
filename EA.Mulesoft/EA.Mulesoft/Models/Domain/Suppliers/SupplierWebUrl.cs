using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Suppliers
{
    [Table("WebUrl", Schema = Supplier.SCHEMA)]
    public class SupplierWebUrl : WebUrl
    {
    }
}
