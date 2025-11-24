using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Organizations
{
    [Table("WorktagCostCenterProfileRestrictedToCompany", Schema = Organization.SCHEMA)]
    public class RestrictedToCompany : BaseModel
    {
        public string OrganizationType { get; set; }

        [JsonProperty("Organization_id")]
        public string OrganizationID { get; set; }
    }
}
