using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("CertificationAchievement", Schema = Worker.SCHEMA)]
    public class CertificationAchievement : BaseModel
    {
        [JsonProperty("Certification_Data")]
        public IList<CertificationData> CertificationData { get; set; }
    }
}