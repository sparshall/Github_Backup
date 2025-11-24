using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicPrograms
{
    [Table("AddableConfigurations", Schema = AcademicProgram.SCHEMA)]
    public class AddableConfiguration : BaseModel
    {
        [JsonProperty("AcademicUnit_id")]
        public string AcademicUnitId { get; set; }
        public IList<AdditionalAcademicLevel> AdditionalAcademicLevels { get; set; }
        public IList<AdditionalProgramOfStudyType> AdditionalProgramOfStudyTypes { get; set; }
        public bool AdditionalIncludeAll { get; set; }
        public IList<IncludedAddableProgramsOfStudy> IncludedAddableProgramsOfStudy { get; set; }
        public IList<ExcludedAddableProgramsOfStudy> ExcludedAddableProgramsOfStudy { get; set; }
        public bool StackableIncludeAll { get; set; }
        public IList<IncludedStackableProgramsOfStudy> IncludedStackableProgramsOfStudy { get; set; }
        public IList<ExcludedStackableProgramsOfStudy> ExcludedStackableProgramsOfStudy { get; set; }
    }
}
