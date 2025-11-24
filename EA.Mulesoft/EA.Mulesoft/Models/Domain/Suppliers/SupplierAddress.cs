using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Suppliers
{
    [Table("Address", Schema = Supplier.SCHEMA)]
    public class SupplierAddress : Address
    {
    }
}
