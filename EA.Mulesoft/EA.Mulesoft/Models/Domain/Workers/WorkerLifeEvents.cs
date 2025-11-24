using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("LifeEvents", Schema = Worker.SCHEMA)]
    public class WorkerLifeEvents : LifeEvents
    {
    }
}
