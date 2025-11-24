using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicPrograms
{
    [Table("AdditionalProgramOfStudyTypes", Schema = AcademicProgram.SCHEMA)]
    public class AdditionalProgramOfStudyType : BaseModel
    {
        [JsonProperty("ProgramOfStudyType_id")]
        public string ProgramOfStudyTypeId { get; set; }
    }
}
