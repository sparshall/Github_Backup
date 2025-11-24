using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wdhrsistoarchpersl.Models.StudentsV2
{
    [Table("AcademicRecordsforStudent", Schema = StudentV2.SCHEMA)]
    public class AcademicRecordsforStudent : BaseModel
    {
        [JsonProperty("StudentRecord_id")]
        public string StudentRecordId { get; set; }
        public string StudentRecord { get; set; }
        public string StudentRecordStatus_id { get; set; }
        public string StudentRecordStatus { get; set; }
        public string AcademicUnit_id { get; set; }
        public string AcademicUnit { get; set; }
        public string AcademicLevel_id { get; set; }
        public string AcademicLevel { get; set; }
        public List<StudentProgramofStudy> StudentProgramofStudyRecords { get; set; }
        public List<Registrations> Registrations { get; set; }
    }
}
