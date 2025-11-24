using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicPeriods
{
    [Table("AcademicPeriodUsage", Schema = AcademicPeriod.SCHEMA)]
    public class AcademicPeriodUsage : BaseModel 
    {
        [JsonProperty("AcademicPeriodUsage_id")]
        public string AcademicPeriodUsageId { get; set; }
    }
}
