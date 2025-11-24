using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("JournalWorktag", Schema = BaseFinancial.SCHEMA)]
    public class BalancingWorktag : BaseModel
    {
        public string Worktag { get; set; }

        [JsonProperty("Worktag_id")]
        public string WorktagId { get; set; }

        public string WorktagType { get; set; }

        public bool IsNullOrEmpty()
        {
            return string.IsNullOrEmpty(Worktag)
                && string.IsNullOrEmpty(WorktagId)
                && string.IsNullOrEmpty(WorktagType);
        }
    }
}
