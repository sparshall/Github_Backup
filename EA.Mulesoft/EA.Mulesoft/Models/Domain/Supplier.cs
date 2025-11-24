using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using EA.Mulesoft.Models.Domain.Suppliers;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    [Table("Suppliers", Schema = SCHEMA)]
    public class Supplier
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamsupplier";

        [Key]
        [JsonProperty("Supplier_id")]
        public string SupplierId { get; set; }

        public AreasChanged AreasChanged { get; set; }

        public SupplierContact Contact { get; set; }

        public string DUNSNumber { get; set; }

        public IList<SupplierClassification> SupplierClassification { get; set; } = new List<SupplierClassification>();

        public string SupplierName { get; set; }

        [JsonProperty("SupplierReference_id")]
        public string SupplierReferenceId { get; set; }


        [JsonProperty("Tax_id")]
        public string TaxId { get; set; }

        public string TermDays { get; set; }

        #region EntityFrameworkCore Array Properties

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [NotMapped]
        public IList<string> SupplierCategory { get; set; } = new List<string>();
        [Column("SupplierCategory")]
        public string SupplierCategoryAsString
        {
            get { return string.Join(',', SupplierCategory); }
            set { SupplierCategory = value.Split(',').ToList(); }
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [NotMapped]
        public IList<string> SupplierGroup { get; set; } = new List<string>();
        [Column("SupplierGroup")]
        public string SupplierGroupAsString
        {
            get { return string.Join(',', SupplierGroup); }
            set { SupplierGroup = value.Split(',').ToList(); }
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [NotMapped]
        public IList<string> StatusCode { get; set; } = new List<string>();
        [Column("StatusCode")]
        public string StatusCodeAsString
        {
            get { return string.Join(',', StatusCode); }
            set { StatusCode = value.Split(',').ToList(); }
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [NotMapped]
        public IList<string> TaxAuthorityFormType { get; set; } = new List<string>();
        [Column("TaxAuthorityFormType")]
        public string TaxAuthorityFormTypeAsString
        {
            get { return string.Join(',', TaxAuthorityFormType); }
            set { TaxAuthorityFormType = value.Split(',').ToList(); }
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [NotMapped]
        public IList<string> TINType { get; set; } = new List<string>();
        [Column("TINType")]
        public string TINTypeAsString
        {
            get { return string.Join(',', TINType); }
            set { TINType = value.Split(',').ToList(); }
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [NotMapped]
        public IList<string> TermsRate { get; set; } = new List<string>();
        [Column("TermsRate")]
        public string TermsRateAsString
        {
            get { return string.Join(',', TermsRate); }
            set { TermsRate = value.Split(',').ToList(); }
        }

        #endregion
    }
}