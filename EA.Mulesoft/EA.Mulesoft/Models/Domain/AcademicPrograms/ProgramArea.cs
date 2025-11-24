using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicPrograms
{
    [Table("ProgramAreas", Schema = AcademicProgram.SCHEMA)]
    public class ProgramArea : BaseModel
    {
        [JsonProperty("ProgramArea_id")]
        public string ProgramAreaId { get; set; }
    }
}
