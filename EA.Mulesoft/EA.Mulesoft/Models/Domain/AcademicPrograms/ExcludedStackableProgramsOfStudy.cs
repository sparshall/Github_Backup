using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicPrograms
{
    [Table("ExcludedStackableProgramsOfStudy", Schema = AcademicProgram.SCHEMA)]
    public class ExcludedStackableProgramsOfStudy : BaseModel
    {
        [JsonProperty("ProgramOfStudy_id")]
        public string ProgramOfStudy_id { get; set; }
    }
}
