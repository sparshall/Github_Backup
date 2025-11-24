using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Suppliers
{
    [Table("AreasChanged", Schema = Supplier.SCHEMA)]
    public class AreasChanged : BaseModel
    {
        public bool SupplierAndTaxDetails { get; set; }

        public bool PaymentDetails { get; set; }

        public bool SupplierHierarchy { get; set; }

        public bool ContactInformation { get; set; }

        public bool SettlementBankAccount { get; set; }

        public bool AlternateNames { get; set; }

        public bool ProcurementOptions { get; set; }

        public bool Classifications { get; set; }

        public bool ContingentWorkerOptions { get; set; }

        public bool Attachments { get; set; }

        public bool RelatedWorkTags { get; set; }
    }
}
