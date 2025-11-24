using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    public class InternalServiceDeliveryLineItem
    {
        [JsonProperty("Line_id", NullValueHandling = NullValueHandling.Ignore)]
        public string LineId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int LineNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IntercompanyAffiliate { get; set; }

        [JsonProperty("InternalCatalog_id", NullValueHandling = NullValueHandling.Ignore)]
        public string InternalCatalogId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ItemDescription { get; set; }

        [JsonProperty("SpendCategory_id", NullValueHandling = NullValueHandling.Ignore)]
        public string SpendCategoryId { get; set; }

        [JsonProperty("RevenueCategory_id", NullValueHandling = NullValueHandling.Ignore)]
        public string RevenueCategoryId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Quantity { get; set; }

        [JsonProperty("UnitOfMeasure_id", NullValueHandling = NullValueHandling.Ignore)]
        public string UnitOfMeasureId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public decimal? UnitCost { get; set; }

        [JsonIgnore]
        public decimal? ExtendedAmount { get; set; }
        [JsonProperty("ExtendedAmount", NullValueHandling = NullValueHandling.Ignore)]
        public string ExtendedAmountAsString
        {
            get
            {
                return ExtendedAmount?.ToString() ?? string.Empty;
            }
            set
            {
                ExtendedAmount = string.IsNullOrEmpty(value) ? default : decimal.Parse(value);
            }
        }

        [JsonProperty("Requester_id", NullValueHandling = NullValueHandling.Ignore)]
        public string RequesterId { get; set; }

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
        public IList<InternalServiceDeliveryLineSplit> LineSplit { get; set; }
    }
}
