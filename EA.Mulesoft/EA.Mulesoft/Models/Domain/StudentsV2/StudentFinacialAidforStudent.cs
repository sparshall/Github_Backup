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
    [Table("FinancialAidRecordforStudent", Schema = StudentV2.SCHEMA)]
    public class FinancialAidRecordforStudentData : BaseModel
    {
        [JsonProperty("FinancialAidRecord_id")]
        public string FinancialAidRecordId { get; set; }
        public string FinancialAidRecord { get; set; }
        public List<AcademicRecordsforStudent> AcademicRecordsforStudent { get; set; }
    }

}
