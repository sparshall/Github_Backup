using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.FinancialProjects
{
    [Table("Projects", Schema = SCHEMA)]
    public class Project : BaseModel
    {
        [JsonIgnore]
        [NotMapped]
        public const string SCHEMA = "eamfinproj";

        [JsonProperty("Project_id")]
        public string ProjectId { get; set; }
        [JsonProperty("ProjectHierarchy_id")]
        public string ProjectHierarchyId { get; set; }
        public string ProjectHierarchy { get; set; }
        [JsonProperty("Company_id")]
        public string CompanyId { get; set; }
        public string Company { get; set; }
        [JsonProperty("ExternalProject_id")]
        public string ExternalProjectId { get; set; }
        public string ProjectName { get; set; }
        public string Status { get; set; }
        public string DocumentStatus { get; set; }
        public bool IsLocked { get; set; }
        public bool IsWorktagOnly { get; set; }
        public bool IsBillable { get; set; }
        public bool IsCapital { get; set; }
        public ProjectOwner ProjectOwner { get; set; }
        public List<ProjectGroups> ProjectGroups { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        [Column(TypeName = "decimal(7,4)")]
        public decimal OverallPercentComplete { get; set; }
        [Column(TypeName = "decimal(7,4)")]
        public decimal Probability { get; set; }
        public string CurrencyType { get; set; }
        [Column(TypeName = "decimal(26,6)")]
        public decimal EstimatedBudget { get; set; }
        [Column(TypeName = "decimal(26,6)")]
        public decimal EstimatedRevenue { get; set; }
        [Column(TypeName = "decimal(26,6)")]
        public decimal RealizedRevenue { get; set; }
        public BalancingWorktag BalancingWorktag { get; set; }
        public List<BalancingWorktag> OptionalBalancingWorktags { get; set; }
        public List<WorkTag> WorkTags { get; set; }
    }
}
