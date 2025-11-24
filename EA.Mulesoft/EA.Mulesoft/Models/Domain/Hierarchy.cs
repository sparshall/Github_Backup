using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    [Table("Hierarchy", Schema = Organization.SCHEMA)]
    public class Hierarchy : BaseModel
    {
        [Obsolete("This property was removed from the specification. Please use the IncludedInOrganizations collection instead.")]
        [JsonProperty("IncludedInOrganizations_id")]
        public string IncludedInOrganizationsId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Include)]
        public IList<HierarchyId> IncludedInOrganizations { get; set; } = new List<HierarchyId>();

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IList<HierarchyId> IncludedOrganizations { get; set; } = new List<HierarchyId>();

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IList<HierarchyId> SubordinateOrganizations { get; set; } = new List<HierarchyId>();

        [JsonProperty("SuperiorOrganization_id")]
        public string SuperiorOrganizationId { get; set; }

        [JsonProperty("TopLevelOrganization_id")]
        public string TopLevelOrganizationId { get; set; }
    }
}
