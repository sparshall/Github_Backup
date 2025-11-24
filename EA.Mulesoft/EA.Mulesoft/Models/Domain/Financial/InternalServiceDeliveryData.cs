using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("ISDOutboundData", Schema = InternalServiceDeliveryOutbound.SCHEMA)]
    public class InternalServiceDeliveryData : BaseModel
    {
        [JsonProperty("IntercompanyInternalServiceDelivery")]
        public string InterCompanyInternalServiceDelivery { get; set; }

        [JsonProperty("InternalServiceDeliveryID")]
        public string InternalServiceDeliveryId { get; set; }

        public string DocumentDate { get; set; }

        public string ApprovedOnDate { get; set; }

        public string Memo { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [NotMapped]
        public IList<string> DocumentStatus { get; set; }
        [Column("DocumentStatus")]
        public string DocumentStatusAsString
        {
            get { return string.Join(',', DocumentStatus); }
            set { DocumentStatus = value.Split(',').ToList(); }
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [NotMapped]
        public IList<string> Currency { get; set; }
        [Column("Currency")]
        public string CurrencyAsString
        {
            get { return string.Join(',', Currency); }
            set { Currency = value.Split(',').ToList(); }
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [NotMapped]
        public IList<string> WorkTags { get; set; }
        [Column("WorkTags")]
        public string WorkTagsAsString
        {
            get { return string.Join(',', WorkTags); }
            set { WorkTags = value.Split(',').ToList(); }
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [NotMapped]
        public IList<string> Company { get; set; }
        [Column("Company")]
        public string CompanyAsString
        {
            get { return string.Join(',', Company); }
            set { Company = value.Split(',').ToList(); }
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [NotMapped]
        public IList<string> InternalServiceProvider { get; set; }
        [Column("InternalServiceProvider")]
        public string InternalServiceProviderAsString
        {
            get { return string.Join(',', InternalServiceProvider); }
            set { InternalServiceProvider = value.Split(',').ToList(); }
        }

        public IList<InternalServiceDeliveryLine> InternalServiceDeliveryLines { get; set; }
    }
}
