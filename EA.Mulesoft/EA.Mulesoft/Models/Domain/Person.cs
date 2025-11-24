using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    /// <summary>
    /// Base class for all data models representing responses from the /Person API endpoints.
    /// </summary>
    public class Person
    {
        [JsonProperty("Universal_id")]
        public string UniversalId { get; set; }
        [JsonProperty("Badge_id")]
        public string BadgeId { get; set; }
        [Key]
        [Required]
        [JsonProperty("Worker_id")]
        //[MaxLength(255)]
        public string WorkerId { get; set; }

        [JsonProperty("Legacy_Employee_ID")]
        public string LegacyEmployeeId { get; set; }

        public virtual Name Name { get; set; }

        public virtual Biographic Biographic { get; set; }

        public virtual Contact Contact { get; set; }

        public virtual Demographic Demographic { get; set; }

        public virtual IList<Education> Education { get; set; }

        [JsonProperty("GovernmentIDs")]
        public virtual IList<GovernmentId> GovernmentIds { get; set; }

        public virtual IList<Visa> Visas { get; set; }

        [JsonProperty("ORCID_id")]
        public string ORCIDId { get; set; }

        [JsonProperty("Commons_id")]
        public string CommonsId { get; set; }

        public string WUSTLKey { get; set; }
        public string WUSTLKeyStatus { get; set; }
    }
}
