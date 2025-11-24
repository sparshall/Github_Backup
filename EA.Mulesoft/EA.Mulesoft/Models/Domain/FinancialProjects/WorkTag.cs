using EA.Mulesoft.Models.Domain.FinancialGrants;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.FinancialProjects
{
    [Table("WorkTags", Schema = Project.SCHEMA)]
    public class WorkTag : BaseModel
    {
        [JsonProperty("WorktagType")]
        public WorkTagType WorktagType { get; set; }
        public string WorktagIdType { get; set; }
        public WorkTagId Default { get; set; }
        public List<WorkTagId> AllowedList { get; set; }
        public bool RequiredOnTransaction { get; set; }
        public bool RequiredOnTransactionForValidation { get; set; }
    }
}
