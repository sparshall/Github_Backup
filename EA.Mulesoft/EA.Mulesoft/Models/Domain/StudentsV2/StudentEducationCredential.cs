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
    [Table("EducationalCredential", Schema = StudentV2.SCHEMA)]
    public class EducationalCredentials : BaseModel
    {
        [JsonProperty("EducationalCredential_id")]
        public string EducationalCredentialId { get; set; }
        public string EducationalCredential { get; set; }
    }
}
