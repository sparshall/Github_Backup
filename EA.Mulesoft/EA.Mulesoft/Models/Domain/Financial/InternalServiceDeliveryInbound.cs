using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    public class InternalServiceDeliveryInbound
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public BusinessProcessComment BusinessProcessComment { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool Autocomplete { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool IsdSubmit { get; set; }

        [JsonProperty("InternalServiceDeliveryID", NullValueHandling = NullValueHandling.Ignore)]
        public string InternalServiceDeliveryId { get; set; }

        [JsonProperty("Company_id", NullValueHandling = NullValueHandling.Ignore)]
        public string CompanyId { get; set; }

        [JsonProperty("InternalServiceProvider_id", NullValueHandling = NullValueHandling.Ignore)]
        public string InternalServiceProviderId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CurrencyType { get; set; }

        [JsonIgnore]
        public DateTimeOffset? DocumentDate { get; set; }
        [JsonProperty("DocumentDate", NullValueHandling = NullValueHandling.Ignore)]
        public string DocumentDateAsString
        {
            get
            {
                return DocumentDate?.ToString("yyyy-MM-dd");
            }
            set
            {
                if (DateTime.TryParse(value, out DateTime result))
                {
                    DocumentDate = result;
                }
                else
                {
                    DocumentDate = null;
                }
            }
        }

        [JsonIgnore]
        public DateTimeOffset? DeliveryDate { get; set; }
        [JsonProperty("DeliveryDate", NullValueHandling = NullValueHandling.Ignore)]
        public string DeliveryDateAsString
        {
            get
            {
                return DeliveryDate?.ToString("yyyy-MM-dd");
            }
            set
            {
                if (DateTime.TryParse(value, out DateTime result))
                {
                    DeliveryDate = result;
                }
                else
                {
                    DeliveryDate = null;
                }
            }
        }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Memo { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IList<WorkTag> Worktags { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IList<InternalServiceDeliveryLineItem> InternalServiceDeliveryLines { get; set; }
    }
}
