using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Organizations
{
    [Table("WorktagCostCenterProfile", Schema = Organization.SCHEMA)]
    public class CostCenterProfile : BaseModel
    {
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? AvailabilityDate { get; set; }

        public bool IncludeOrganizationCodeinName { get; set; }

        public bool IncludeOrganizationIDinName { get; set; }

        [JsonProperty("Active")]
        public bool IsActive { get; set; }

        public string OrganizationCode { get; set; }

        [JsonProperty("OrganizationContainer_id")]
        public string OrganizationContainerId { get; set; }

        [JsonProperty("Organization_id")]
        public string OrganizationId { get; set; }

        public string OrganizationName { get; set; }

        public string OrganizationSubType { get; set; }

        public IList<Worktag> Worktags { get; set; } = new List<Worktag>();

        public IList<RestrictedToCompany> RestrictedToCompanies { get; set; } = new List<RestrictedToCompany>();
    }
}
