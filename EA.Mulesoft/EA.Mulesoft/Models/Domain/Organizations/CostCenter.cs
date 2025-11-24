using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Organizations
{
    [Table("WorktagCostCenter", Schema = Organization.SCHEMA)]
    public class CostCenter : BaseModel
    {
        [NotMapped]
        public const string SCHEMA = "eamworktag";

        [JsonProperty("CostCenter_id")]
        public string CostCenterId { get; set; }

        public CostCenterProfile CostCenterProfile { get; set; }

        [ForeignKey("CostCenterProfile")]
        public int CostCenterProfileId { get; set; }
    }
}
