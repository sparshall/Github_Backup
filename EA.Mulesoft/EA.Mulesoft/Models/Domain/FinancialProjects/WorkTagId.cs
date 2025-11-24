using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.FinancialProjects
{
    [Table("WorkTagIds", Schema = Project.SCHEMA)]
    public class WorkTagId : BaseModel
    {
        public string Worktag_id { get; set; }
    }
}
