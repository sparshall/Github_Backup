using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.FinancialProjects
{
    [Table("WorkTagTypes", Schema = Project.SCHEMA)]
    public class WorkTagType : BaseModel
    {
        public string Description { get; set; }
        public string type { get; set; }
        public string content { get; set; }
    }
}
