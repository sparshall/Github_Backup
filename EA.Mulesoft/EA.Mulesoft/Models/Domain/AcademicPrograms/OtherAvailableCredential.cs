using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicPrograms
{
    [Table("OtherAvailableCredentials", Schema = AcademicProgram.SCHEMA)]
    public class OtherAvailableCredential : BaseModel
    {
        [JsonProperty("EducationalCredential_id")]
        public string EducationalCredentialId { get; set; }
    }
}
