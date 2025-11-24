using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("ISPCompany", Schema = BaseFinancial.SCHEMA)]
    public class ISPCompany : BaseModel
    {
        [JsonProperty("Organization_id")]
        public string Organization_id { get; set; }

        [JsonProperty("OrganizationType")]
        public string OrganizationType { get; set; }
    }
}
