using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("GovernmentId", Schema = Worker.SCHEMA)]
    public class WorkerGovernmentId : GovernmentId
    {
        public string WorkerId { get; set; }
        public Worker Worker { get; set; }
    }
}
