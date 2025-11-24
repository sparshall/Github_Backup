using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wdhrsistoarchpersl.Models.StudentsV2
{
    [Table("StudentEthnicity", Schema = StudentV2.SCHEMA)]
    public class Ethnicities : BaseModel
    {
        [JsonProperty("Ethnicities")]
        public string Ethnicity { get; set; }
    }
}
