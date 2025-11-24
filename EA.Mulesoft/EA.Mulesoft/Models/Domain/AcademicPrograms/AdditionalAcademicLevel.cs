using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicPrograms
{
    [Table("AdditionalAcademicLevels", Schema = AcademicProgram.SCHEMA)]
    public class AdditionalAcademicLevel : BaseModel
    {
        [JsonProperty("AcademicLevel_id")]
        public string AcademicLevelId { get; set; }
    }
}
