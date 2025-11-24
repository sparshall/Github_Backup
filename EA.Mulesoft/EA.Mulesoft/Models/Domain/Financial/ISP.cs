using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("ISP", Schema = BaseFinancial.SCHEMA)]
    public class ISP : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamisp";

        [JsonProperty("InternalServiceProvider_id")]
        public string ISPId { get; set; }

        [JsonProperty("InternalServiceProviderReference_id")]
        public string InternalServiceProviderReferenceId { get; set; }

        public string InternalServiceProviderName { get; set; }

        public string Status { get; set; }

        public IList<ISPCompany> Companies { get; set; } = new List<ISPCompany>();

        public string Description { get; set; }

        public string RevenueCategory { get; set; }

        public string CurrencyType { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ReviewDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? NextReviewDate { get; set; }

        public IList<ISPWorkTag> Worktags { get; set; } = new List<ISPWorkTag>();
    }
}
