using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Name", Schema = Worker.SCHEMA)]
    public class WorkerName : Name
    {
    }
}
