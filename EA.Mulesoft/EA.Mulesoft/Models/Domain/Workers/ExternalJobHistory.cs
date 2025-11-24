using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("ExternalJobHistory", Schema = Worker.SCHEMA)]
    public class ExternalJobHistory : BaseModel
    {
        [JsonProperty("Job_History_Data")]
        public IList<JobHistoryData> JobHistoryData { get; set; }
        public string WorkerId { get; set; }
        public Worker Worker { get; set; }
    }
}