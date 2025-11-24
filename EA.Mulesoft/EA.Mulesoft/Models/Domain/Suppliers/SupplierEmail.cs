using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Suppliers
{
    [Table("Email", Schema = Supplier.SCHEMA)]
    public class SupplierEmail : Email
    {
    }
}
