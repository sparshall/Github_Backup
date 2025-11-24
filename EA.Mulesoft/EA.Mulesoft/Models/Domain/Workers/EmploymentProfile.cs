using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using EA.Mulesoft.Extensions;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("EmploymentProfile", Schema = Worker.SCHEMA)]
    public class EmploymentProfile : BaseModel
    {
        public string Status { get; set; }

        public string Campus { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? TotalFTE { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? ContinuousServiceDate { get; set; }

        public string CostCenterHierarchyRollup { get; set; }

        public string OptOutWURecord { get; set; }

        public string LocationHierarchy { get; set; }

        public string OptOutTotalDirectoryInfo { get; set; }

        public IList<EmploymentPosition> EmploymentPosition { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? OrigHireDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        [JsonProperty("Terminationdate")]
        public DateTimeOffset? TerminationDate { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DateTimeOffset? LastTerminationDate { get; set; }

        public string WorkerType { get; set; }

        public string CampusMailStop { get; set; }

        public string SuppressEmailinPublicDir { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? HireDate { get; set; }

        /// <summary>
        /// EA-5740
        /// Gets or sets the <see cref="string"/> value for student status. "Y" if true; otherwise NULL.
        /// </summary>
        public string IsActiveStudent { get; set; }

        public bool? IsManager { get; set; }

        /// <summary>
        /// Calculated property. Based on the presence and value of <see cref="IsActiveStudent"/>, provides a <see cref="bool"/> indicator for this field.
        /// </summary>
        [JsonIgnore]
        [NotMapped]
        public bool IsStudent => IsActiveStudent.ToBoolean();

        /// <summary>
        /// EA-7959
        /// This field indicates if the worker has grant allocation. "Y" is true; otherwise NULL.
        /// </summary>
        public string PaidByGrant { get; set; }

        /// <summary>
        /// Calculated property. Based on the presence and value of <see cref="PaidByGrant"/>, provides a <see cref="bool"/> indicator for this field.
        /// </summary>
        [JsonIgnore]
        [NotMapped]
        public bool IsPaidByGrant => PaidByGrant.ToBoolean();

        public int? RetireeIndicator { get; set; }

        public string WorkerPrimaryPositionType { get; set; }

        [JsonProperty("WorkerNationalProvider_id")]
        public string WorkerNationalProviderId { get; set; }
    }
}
