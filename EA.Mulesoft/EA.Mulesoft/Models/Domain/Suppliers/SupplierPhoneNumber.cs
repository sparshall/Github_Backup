using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Suppliers
{
    [Table("PhoneNumber", Schema = Supplier.SCHEMA)]
    public class SupplierPhoneNumber : PhoneNumber
    {
    }
}
