using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Education", Schema = Worker.SCHEMA)]
    public class WorkerEducation : Education
    {
        [JsonProperty("Education_Data")]
        public new IList<WorkerEducationData> EducationData { get; set; }
        public string WorkerId { get; set; }
        public Worker Worker { get; set; }
    }
}
