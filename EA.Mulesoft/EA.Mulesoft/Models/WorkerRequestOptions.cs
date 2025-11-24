using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using EA.Mulesoft.Models.Domain.Workers;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public enum WorkerType
    {
        [EnumMember(Value = "contingent")]
        Contingent,
        [EnumMember(Value = "employee")]
        Worker
    }

    public enum WorkerIdType
    {
        [EnumMember(Value = "universalid")]
        UniversalId,
        [EnumMember(Value = "workerid")]
        WorkerId
    }

    public sealed class WorkerRequestOptions
        : BaseRequestOptions
    {

        public DateTimeOffset? DeltaFrom { get; set; }

        public DateTimeOffset? DeltaTo { get; set; }

        /// <summary>
        /// Comma separated list of Worker_id or Universal_id. Worker_id requires that the idtype=workerid is also supplied.
        /// </summary>
        public IList<string> IDs { get; set; } = null;

        /// <summary>
        /// Indicator needed when ids query parameter is not Universal_id. Currently only supports the value of 'workerid.'
        /// </summary>
        /// <remarks>This parameter is only included by WorkerQueryStringHelper when the value is not UniversalId.</remarks>
        public WorkerIdType IDType { get; set; } = WorkerIdType.UniversalId;

        public string OrganizationId { get; set; }

        public IList<SectionType> Sections { get; set; }

        public bool ExcludeContingentWorkers { get; set; }

        [JsonProperty("include_deleted")]
        public bool IncludeDeleted { get; set; }

        [JsonProperty("include_terminationdata")]
        public bool IncludeTerminationData { get; set; }

        public bool UseBulkEndPoint { get; set; }

        public int MaxRecord { get; set; }

        /// <summary>
        /// SQL query used to define a list of workers to fetch.
        /// Table structure follows output JSON structure, but parent tables will need to be surrounded by square brackets.
        /// </summary>
        /// <example>options.QueryString = "[Contact.EmailAddresses].EmailAddress='Xm.house@wustl.edu'";</example>
        /// <example>options.QueryString = "[Contact.EmailAddresses].EmailAddress IN ('Xmarkd@wustl.edu','Xm.house@wustl.edu')";</example>
        [JsonProperty("query")]
        public string QueryString { get; set; }

        public WorkerStatus Status { get; set; } = WorkerStatus.All;

        public WorkerType? Type { get; set; }

        public int FutureHireDateDays { get; set; } = 90;

        public bool UseFutureHireDate { get; set; } = false;
    }
}
