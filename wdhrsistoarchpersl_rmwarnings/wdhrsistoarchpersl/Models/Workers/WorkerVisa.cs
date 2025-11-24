using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Visa", Schema = Worker.SCHEMA)]
    public class WorkerVisa : Visa
    {
        public string WorkerId { get; set; }
        public Worker Worker { get; set; }
    }
}
