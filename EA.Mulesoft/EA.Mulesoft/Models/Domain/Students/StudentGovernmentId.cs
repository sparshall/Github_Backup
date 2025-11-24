using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Students
{
    [Table("GovernmentIds", Schema = Student.SCHEMA)]
    public class StudentGovernmentId : BaseModel
    {
        [JsonProperty("IDNumber")]
        public string IdNumber { get; set; }

        [JsonProperty("IDNumber_SHA512", NullValueHandling = NullValueHandling.Ignore)]
        public string IdNumberHash { get; set; }

        [JsonProperty("IDType")]
        public string IdType { get; set; }
    }
}
