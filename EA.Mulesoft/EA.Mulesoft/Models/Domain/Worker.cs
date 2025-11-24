using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using EA.Mulesoft.Models.Domain.Workers;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    [Table("Workers", Schema = SCHEMA)]
    public class Worker : Person
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamworker";

        public BenefitEnrollment BenefitEnrollment { get; set; }

        public Photos Photos { get; set; }

        public EmploymentProfile EmploymentProfile { get; set; }

        public IList<ExternalJobHistory> ExternalJobHistory { get; set; }

        public Certification Certification { get; set; }

        public Compensation Compensation { get; set; }

        public IList<Staffing> Staffing { get; set; }

        public string PrimaryAffiliation { get; set; }

        [JsonProperty("Role")]
        public IList<UserRole> UserRole { get; set; }

        public Memberships Memberships { get; set; }

        #region Property Overrides

        public new WorkerBiographic Biographic { get; set; }

        public new WorkerContact Contact { get; set; }

        public new WorkerDemographic Demographic { get; set; }

        public new IList<WorkerEducation> Education { get; set; }

        [JsonProperty("GovernmentIDs")]
        public new IList<WorkerGovernmentId> GovernmentIds { get; set; }

        public new WorkerName Name { get; set; }

        public new IList<WorkerVisa> Visas { get; set; }

        #endregion
    }
}
