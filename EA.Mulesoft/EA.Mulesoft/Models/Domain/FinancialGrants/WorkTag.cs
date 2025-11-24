using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.FinancialGrants
{
    [Table("WorkTags", Schema = Grant.SCHEMA)]
    public class WorkTag : BaseModel
    {
        public string WorktagTypeDesc { get; set; }
        public string WorktagType { get; set; }
        public WorkTagId Default { get; set; }
        public List<WorkTagId> AllowedList { get; set; }
        public bool RequiredOnTransaction { get; set; }
        public bool RequiredOnTransactionForValidation { get; set; }
    }
}
