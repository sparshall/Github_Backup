using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Address", Schema = Worker.SCHEMA)]
    public class WorkerAddress : Address
    {
    }
}
