using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("EarnedCredentials", Schema = StudentV2.SCHEMA)]
    public class StudentEarnedCredential : BaseModel
    {
        [JsonProperty("ConferredCredential_id")]
        public string ConferredCredentialId { get; set; }
        public string ConferredCredential { get; set; }
    }
}
