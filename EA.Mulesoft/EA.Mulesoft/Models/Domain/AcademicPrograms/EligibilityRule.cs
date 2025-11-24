using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicPrograms
{
    [Table("EligibilityRules", Schema = AcademicProgram.SCHEMA)]
    public class EligibilityRule : BaseModel
    {
        [JsonProperty("EligibilityRule_id")]
        public string EligibilityRuleId { get; set; }
    }
}
