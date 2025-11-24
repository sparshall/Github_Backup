using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicPrograms
{
    [Table("IncludedAddableProgramsOfStudy", Schema = AcademicProgram.SCHEMA)]
    public class IncludedAddableProgramsOfStudy : BaseModel
    {
        [JsonProperty("ProgramOfStudy_id")]
        public string ProgramOfStudyId { get; set; }
    }
}
