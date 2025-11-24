using System;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class IsdOutboundRequestOptions
        : BaseRequestOptions
    {
        /// <summary>
        /// Comma separated list of Worker_id values.
        /// </summary>
        [JsonProperty("ApprovedByWorker_id")]
        public string ApprovedByWorkerId { get; set; }

        /// <summary>
        /// The start date of the date range in which to retrieve records.
        /// </summary>
        public DateTimeOffset? AsOfEffectiveDate { get; set; }

        /// <summary>
        /// The end date of the date range in which to retrieve records.
        /// </summary>
        public DateTimeOffset? AsOfEntryDate { get; set; }

        /// <summary>
        /// Comma separated list of Company IDs.
        /// </summary>
        [JsonProperty("Company_id")]
        public string CompanyId { get; set; }

        /// <summary>
        /// Comma separated list of Worker_id values.
        /// </summary>
        [JsonProperty("CreatedByWorker_id")]
        public string CreatedByWorkerId { get; set; }

        public DateTimeOffset? DocumentDateOnOrAfter { get; set; }

        public DateTimeOffset? DocumentDateOnOrBefore { get; set; }

        /// <summary>
        /// Comma separated list of Document Status values (DRAFT, IN PROGRESS, APPROVED, CANCELED, etc).
        /// </summary>
        public string DocumentStatus { get; set; }

        public string InterCompanyInternalServiceDelivery { get; set; }

        [JsonProperty("InternalCatalog_id")]
        public string InternalCatalogId { get; set; }

        /// <summary>
        /// Comma separated list of Internal Service Delivery Document IDs.
        /// </summary>
        [JsonProperty("ISD_id")]
        public string IsdId { get; set; }

        /// <summary>
        /// Comma separated list of Internal Service Provider IDs.
        /// </summary>
        [JsonProperty("ISP_id")]
        public string IspId { get; set; }
    }
}
