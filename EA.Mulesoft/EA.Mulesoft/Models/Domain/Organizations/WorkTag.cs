using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Organizations
{
    [Table("Worktags", Schema = Organization.SCHEMA)]
    public class Worktag : BaseModel
    {
        public IList<WorktagDefault> AllowedList { get; set; } = new List<WorktagDefault>();

        public WorktagDefault Default { get; set; }

        [ForeignKey("Default")]
        public int WorktagDefaultId { get; set; }

        [JsonProperty("RequiredOnTransaction")]
        public bool IsRequiredOnTransaction { get; set; }

        [JsonProperty("RequiredOnTransactionForValidation")]
        public bool IsRequiredOnTransactionForValidation { get; set; }

        public WorktagType WorktagType { get; set; }

        [ForeignKey("WorktagType")]
        public int WorktagTypeId { get; set; }

        public string WorktagIdType { get; set; }
    }
}
