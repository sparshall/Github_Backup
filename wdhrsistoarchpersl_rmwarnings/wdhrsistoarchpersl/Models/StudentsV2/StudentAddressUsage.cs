using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wdhrsistoarchpersl.Models.StudentsV2
{
    [Table("AddressUsage", Schema = StudentV2.SCHEMA)]
    public class StudentAddressUsage : BaseModel
    {
        [JsonProperty("Usage_id")]
        public string UsageId { get; set; }
        public string Usage { get; set; }
    }
}
