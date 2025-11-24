using EA.Mulesoft.Models.Domain.StudentsV2;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("StudentProgramofStudy", Schema = StudentV2.SCHEMA)]
    public class StudentProgramofStudy : BaseModel
    {
        [JsonProperty("StudentProgramofStudyRecord_id")]
        public string StudentProgramofStudyRecordId { get; set; }
        public string StudentProgramofStudyRecord { get; set; }
        public string ProgramofStudyType_id { get; set; }
        public string ProgramofStudyType { get; set; }
        public string ProgramofStudy_id { get; set; }
        public string ProgramofStudy { get; set; }
        public string AcademicUnit_id { get; set; }
        public string AcademicUnit { get; set; }
        public string AcademicLevel_id { get; set; }
        public string AcademicLevel { get; set; }
        public List<EducationalCredentials> EducationalCredentials { get; set; }
        public string StudentProgramofStudyRecordStatus_id { get; set; }
        public string StudentProgramofStudyRecordStatus { get; set; }
        public string DeclareDate { get; set; }
        public string ExpectedCompletionDate { get; set; }
        public string RequirementsEffective { get; set; }
        public List<StudentEarnedCredential> EarnedCredentials { get; set; }
    }
}
