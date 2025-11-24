using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public sealed class WorkerIdsRequestOptions
    {
        /// <summary>
        /// One or more comma separated Academic Unit IDs.
        /// </summary>
        [JsonProperty("AcademicUnit_id")]
        public string AcademicUnitId { get; set; }

        /// <summary>
        /// One or more comma separated Academic Unit Hierarchy IDs.
        /// </summary>
        [JsonProperty("AcademicUnitHierarchy_id")]
        public string AcademicUnitHierarchyId { get; set; }

        /// <summary>
        /// Type of Contingent Workers to return.
        /// </summary>
        public string ContingentWorkerType { get; set; }

        /// <summary>
        /// One or more comma separated Cost Center IDs.
        /// </summary>
        [JsonProperty("CostCenter_id")]
        public string CostCenterId { get; set; }

        /// <summary>
        /// One or more comma separated Cost Center Hierarchy IDs.
        /// </summary>
        [JsonProperty("CostCenterHierarchy_id")]
        public string CostCenterHierarchyId { get; set; }

        /// <summary>
        /// A single Cost Center Hierarchy Rollup ID.
        /// </summary>
        [JsonProperty("CostCenterHierarchyRollup")]
        public string CostCenterHierarchyRollup { get; set; }

        /// <summary>
        /// Type of Employees to return.
        /// </summary>
        public string EmployeeType { get; set; }

        /// <summary>
        /// Only retrieve suppliers with this status.
        /// </summary>
        [JsonProperty("Include_TerminatedWorkers")]
        public bool IncludeTerminatedWorkers { get; set; } = false;

        /// <summary>
        /// One or more comma separated Supervisory Org IDs.
        /// </summary>
        [JsonProperty("SupervisoryOrganization_id")]
        public string SupervisoryOrganizationId { get; set; }

        /// <summary>
        /// Type of Workers to return.
        /// </summary>
        public string WorkerType { get; set; }
    }
}
