using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("MilitaryService", Schema = StudentV2.SCHEMA)]
    public class StudentMilitaryService : BaseModel
    {
        public string SourceSystemIDValue { get; set; }
        [JsonProperty("MilitaryServiceStatus_id")]
        public string MilitaryServiceStatusId { get; set; }
        public string MilitaryServiceStatus { get; set; }
        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? MilitaryDischargeDate { get; set; }
    }
}
