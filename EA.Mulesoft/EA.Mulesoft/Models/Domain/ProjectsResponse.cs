using EA.Mulesoft.Models.Domain.FinancialGrants;
using EA.Mulesoft.Models.Domain.FinancialProjects;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain
{
    public class ProjectsResponse
        : MulesoftResponse<Project>
    {
        [JsonProperty("projects")]
        public override IList<Project> Data { get; set; } = new List<Project>();
    }
}
