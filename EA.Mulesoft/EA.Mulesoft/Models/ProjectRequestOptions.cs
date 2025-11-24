using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models
{
    public class ProjectRequestOptions : BaseRequestOptions
    {
        [JsonProperty("Project_id")]
        public string ProjectId { get; set; }

        [JsonProperty("Effective_Date")]
        public DateTimeOffset? EffectiveDate { get; set; }

        [JsonProperty("Start_Date_From")]
        public DateTimeOffset? StartDateFrom { get; set; }

        [JsonProperty("Start_Date_Through")]
        public DateTimeOffset? StartDateThrough { get; set; }

        [JsonProperty("End_Date_From")]
        public DateTimeOffset? EndDateFrom { get; set; }

        [JsonProperty("End_Date_Through")]
        public DateTimeOffset? EndDateThrough { get; set; }

        [JsonProperty("Project_Status")]
        public string ProjectStatus { get; set; }

        [JsonProperty("ProjectGroup_id")]
        public string ProjectGroupId { get; set; }

        [JsonProperty("ProjectHierarchy_id")]
        public string ProjectHierarchyId { get; set; }

        [JsonProperty("Worktag")]
        public string Worktag { get; set; }
    }
}
